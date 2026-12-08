using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;

using GinRummy.Application.UseCases.AccountProtection;
using GinRummy.Application.UseCases.Authentication;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.Friendships;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Application.UseCases.PlayerCareer;
using GinRummy.Application.UseCases.PlayerCustomization;
using GinRummy.Application.UseCases.PlayerModeration;
using GinRummy.Application.UseCases.PlayerPresence;
using GinRummy.Application.UseCases.SocialCommunication;
using GinRummy.Contracts.Services.DirectDuel;
using GinRummy.Contracts.Services.Friendship;
using GinRummy.Contracts.Services.Gameplay;
using GinRummy.Contracts.Services.PlayerModeration;
using GinRummy.Contracts.Services.SocialCommunication;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.SignUp;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Ports.Accounts.AccessTokens;
using GinRummy.Domain.Ports.Accounts.Emails;
using GinRummy.Domain.Ports.PlayerCareer;
using GinRummy.Domain.Shared;
using GinRummy.Infrastructure;
using GinRummy.Persistence.Persistence;
using GinRummy.Persistence.Repositories;
using GinRummy.Security;
using GinRummy.Services.Hosting;
using GinRummy.Services.Notifiers;
using GinRummy.Services.Services.AccountProtection;
using GinRummy.Services.Services.Authentication;
using GinRummy.Services.Services.DirectDuel;
using GinRummy.Services.Services.Friendships;
using GinRummy.Services.Services.Gameplay;
using GinRummy.Services.Services.PlayerCareer;
using GinRummy.Services.Services.PlayerCustomization;
using GinRummy.Services.Services.PlayerModeration;
using GinRummy.Services.Services.PlayerPresence;
using GinRummy.Services.Services.SocialCommunication;
using Microsoft.Extensions.Logging;

namespace GinRummy.ServerHost
{
    public class Program
    {
        private const string ConnectionStringName = "GinRummyDb";
        private const string LogFolderName = "Logs";
        private const string ProfilePictureFolderName = "ProfilePictures";
        private const string LogFileName = "GinRummy.ServerHost.log";
        private const string SigningKeyVariableName = "GINRUMMY_TOKEN_SIGNING_KEY";

        public static void Main(string[] args)
        {
            using (ILoggerFactory loggerFactory = new FileLoggerFactory(BuildLogFilePath(), LogLevel.Information))
            {
                IErrorHandler faultShield = new FaultShieldErrorHandler(loggerFactory.CreateLogger<FaultShieldErrorHandler>());
                IServiceBehavior faultShieldBehavior = new FaultShieldBehavior(faultShield);
                ServiceHostGroup hostGroup = new ServiceHostGroup(loggerFactory.CreateLogger<ServiceHostGroup>());
                ILogger<Program> hostLogger = loggerFactory.CreateLogger<Program>();
                AppDomain.CurrentDomain.UnhandledException += (sender, e) => HandleDomainUnhandledException(hostLogger, e);
                IEmailSender emailSender = CreateEmailSender(hostLogger);
                BannedPlayerAccounts bannedPlayerAccounts = LoadBannedPlayerAccounts(hostLogger);
                IAccessTokenSigner tokenSigner = new BannedAccountTokenSigner(CreateAccessTokenSigner(hostLogger), bannedPlayerAccounts);
                ILogger<LogInService> logInLogger = loggerFactory.CreateLogger<LogInService>();
                ILogger<SignUpService> signUpLogger = loggerFactory.CreateLogger<SignUpService>();
                ILogger<PlayerProfileService> playerProfileLogger = loggerFactory.CreateLogger<PlayerProfileService>();
                ILogger<AccountSettingsService> accountSettingsLogger = loggerFactory.CreateLogger<AccountSettingsService>();

                PlayerPresenceAnnouncer presenceAnnouncer = new PlayerPresenceAnnouncer(loggerFactory.CreateLogger<PlayerConnection>());
                PlayerPresenceOrchestrator presenceOrchestrator = ComposePlayerPresenceOrchestrator(tokenSigner, presenceAnnouncer);
                ILogger<PlayerPresenceService> presenceLogger = loggerFactory.CreateLogger<PlayerPresenceService>();
                OnlinePlayers<IChatMessageCallback> chatOnlinePlayers = new OnlinePlayers<IChatMessageCallback>(
                    loggerFactory.CreateLogger<WcfCallbackDispatcher<IChatMessageCallback>>());
                ChatHistory chatHistory = new ChatHistory(new SystemClock());
                AccountAccessPolicy chatAccessPolicy = new AccountAccessPolicy(
                    new Argon2PasswordHasher(),
                    tokenSigner,
                    new SystemClock());
                SendMessageUseCase sendMessageUseCase = ComposeSendMessageUseCase(chatOnlinePlayers, chatHistory, chatAccessPolicy);
                ReportMessageUseCase reportMessageUseCase = new ReportMessageUseCase(
                    () => new EntityFrameworkUnitOfWork(ConnectionStringName),
                    chatHistory,
                    new ReportTimeLimits(new SystemClock()));
                AccountAccessPolicy moderationAccessPolicy = new AccountAccessPolicy(
                    new Argon2PasswordHasher(),
                    tokenSigner,
                    new SystemClock());
                OnlinePlayers<IPlayerModerationCallback> moderationOnlinePlayers = new OnlinePlayers<IPlayerModerationCallback>(
                    loggerFactory.CreateLogger<WcfCallbackDispatcher<IPlayerModerationCallback>>());
                PlayerModerationAccess playerModerationAccess = new PlayerModerationAccess(moderationAccessPolicy, moderationOnlinePlayers);
                ILogger<PlayerModerationService> playerModerationLogger = loggerFactory.CreateLogger<PlayerModerationService>();

                OnlinePlayers<IDirectDuelCallback> duelOnlinePlayers = new OnlinePlayers<IDirectDuelCallback>(
                    loggerFactory.CreateLogger<WcfCallbackDispatcher<IDirectDuelCallback>>());
                OnlinePlayers<IGameCallback> gameOnlinePlayers = new OnlinePlayers<IGameCallback>(
                    loggerFactory.CreateLogger<WcfCallbackDispatcher<IGameCallback>>());
                Random deckRandom = new SecureRandom();
                MatchRegistry matchRegistry = new MatchRegistry(() => StandardDeck.CreateShuffled(deckRandom));
                RoundAnnouncer roundAnnouncer = new RoundAnnouncer(gameOnlinePlayers);
                Func<IUnitOfWork> duelUnitOfWorkFactory = () => new EntityFrameworkUnitOfWork(ConnectionStringName);
                MatchRecorder matchRecorder = new MatchRecorder(duelUnitOfWorkFactory, new SystemClock(), chatHistory);
                PlayRoundUseCase playRoundUseCase = new PlayRoundUseCase(matchRegistry, roundAnnouncer, matchRecorder);
                ResumeInterruptedMatches(matchRecorder, matchRegistry, hostLogger);
                ReportConsequencesHandler reportConsequencesHandler = new ReportConsequencesHandler(
                    new PlayerModerationAnnouncer(moderationOnlinePlayers),
                    bannedPlayerAccounts,
                    playRoundUseCase);
                reportMessageUseCase.WarningRecorded += reportConsequencesHandler.HandleWarningRecorded;
                reportMessageUseCase.SanctionRecorded += reportConsequencesHandler.HandleSanctionRecorded;
                reportMessageUseCase.PermanentBanRecorded += reportConsequencesHandler.HandlePermanentBanRecorded;
                AccountAccessPolicy duelAccessPolicy = new AccountAccessPolicy(
                    new Argon2PasswordHasher(),
                    tokenSigner,
                    new SystemClock());
                ChallengeUseCase challengeUseCase = new ChallengeUseCase(
                    new DuelPlayerDirectory(duelUnitOfWorkFactory, duelAccessPolicy, new SystemClock()),
                    new ChallengeBoard(matchRegistry, new ChallengeRecorder(duelUnitOfWorkFactory, new SystemClock()), new SystemClock()),
                    new ChallengeAnnouncer(duelOnlinePlayers, roundAnnouncer));

                OnlinePlayers<IFriendshipCallback> friendshipOnlinePlayers = new OnlinePlayers<IFriendshipCallback>(
                    loggerFactory.CreateLogger<WcfCallbackDispatcher<IFriendshipCallback>>());
                FriendshipAnnouncer friendshipAnnouncer = new FriendshipAnnouncer(friendshipOnlinePlayers);
                FriendRequestTimeLimits friendRequestTimeLimits = new FriendRequestTimeLimits(new SystemClock());
                SendFriendRequestUseCase sendFriendRequestUseCase = new SendFriendRequestUseCase(
                    () => new EntityFrameworkUnitOfWork(ConnectionStringName),
                    friendshipAnnouncer,
                    friendRequestTimeLimits);
                AccountAccessPolicy friendshipAccessPolicy = new AccountAccessPolicy(
                    new Argon2PasswordHasher(),
                    tokenSigner,
                    new SystemClock());
                ViewPendingFriendRequestsUseCase viewPendingFriendRequestsUseCase = new ViewPendingFriendRequestsUseCase(
                    () => new EntityFrameworkUnitOfWork(ConnectionStringName));
                AcceptFriendRequestUseCase acceptFriendRequestUseCase = new AcceptFriendRequestUseCase(
                    () => new EntityFrameworkUnitOfWork(ConnectionStringName),
                    friendshipAnnouncer);
                DeclineFriendRequestUseCase declineFriendRequestUseCase = new DeclineFriendRequestUseCase(
                    () => new EntityFrameworkUnitOfWork(ConnectionStringName),
                    friendshipAnnouncer,
                    friendRequestTimeLimits);
                RemoveFriendUseCase removeFriendUseCase = new RemoveFriendUseCase(
                    () => new EntityFrameworkUnitOfWork(ConnectionStringName),
                    friendshipAnnouncer,
                    friendRequestTimeLimits);
                FriendshipServiceTools friendshipServiceTools = new FriendshipServiceTools(
                    friendshipAccessPolicy,
                    friendshipOnlinePlayers);

                hostGroup.Add(CreateIsolatedHost(
                    typeof(ChatMessageService),
                    () => new ChatMessageService(chatAccessPolicy, sendMessageUseCase, chatOnlinePlayers),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(DirectDuelService),
                    () => new DirectDuelService(duelAccessPolicy, challengeUseCase, duelOnlinePlayers),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(FriendshipService),
                    () => new FriendshipService(friendshipServiceTools, sendFriendRequestUseCase, removeFriendUseCase),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(PendingFriendRequestService),
                    () => new PendingFriendRequestService(friendshipAccessPolicy, viewPendingFriendRequestsUseCase),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(FriendRequestResponseService),
                    () => new FriendRequestResponseService(friendshipAccessPolicy, acceptFriendRequestUseCase, declineFriendRequestUseCase),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(GameService),
                    () => new GameService(duelAccessPolicy, playRoundUseCase, gameOnlinePlayers),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(LeaderboardService),
                    () => ComposeLeaderboardService(tokenSigner),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(PlayerModerationService),
                    () => new PlayerModerationService(playerModerationAccess, reportMessageUseCase, playerModerationLogger),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(LogInService),
                    () => ComposeLogInService(emailSender, tokenSigner, logInLogger),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(PlayerPresenceService),
                    () => new PlayerPresenceService(presenceOrchestrator, presenceAnnouncer, presenceLogger),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(SignUpService),
                    () => ComposeSignUpService(emailSender, signUpLogger),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(PlayerProfileService),
                    () => ComposePlayerProfileService(tokenSigner, presenceAnnouncer, playerProfileLogger),
                    faultShieldBehavior));
                hostGroup.Add(CreateIsolatedHost(
                    typeof(AccountSettingsService),
                    () => ComposeAccountSettingsService(emailSender, tokenSigner, accountSettingsLogger),
                    faultShieldBehavior));

                hostGroup.OpenAll();

                Console.ReadLine();
                hostGroup.CloseAll();
            }
        }

        private static ServiceHost CreateIsolatedHost(
            Type serviceType,
            Func<object> createInstance,
            IServiceBehavior faultShieldBehavior)
        {
            ServiceHost host = new ServiceHost(serviceType);
            host.Description.Behaviors.Add(new InstanceFactoryBehavior(createInstance));
            host.Description.Behaviors.Add(faultShieldBehavior);

            return host;
        }

        private static string BuildLogFilePath()
        {
            string logFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogFolderName);

            return Path.Combine(logFolder, LogFileName);
        }

        private static void HandleDomainUnhandledException(ILogger<Program> logger, UnhandledExceptionEventArgs e)
        {
            logger.LogCritical(e.ExceptionObject as Exception, "An unexpected error stopped the server.");
        }

        private static void ResumeInterruptedMatches(MatchRecorder matchRecorder, MatchRegistry matchRegistry, ILogger<Program> logger)
        {
            try
            {
                foreach (MatchSnapshot snapshot in matchRecorder.RecoverInterruptedMatches())
                {
                    matchRegistry.Resume(snapshot);
                }
            }
            catch (DataException ex)
            {
                logger.LogWarning(ex, "The matches left in progress by the previous run could not be recovered.");
            }
        }

        private static BannedPlayerAccounts LoadBannedPlayerAccounts(ILogger<Program> logger)
        {
            IList<int> bannedPlayerAccountIds = new List<int>();
            try
            {
                using (IUnitOfWork unitOfWork = new EntityFrameworkUnitOfWork(ConnectionStringName))
                {
                    bannedPlayerAccountIds = unitOfWork.ModerationRepository.GetBannedPlayerAccountIds();
                }
            }
            catch (DataException ex)
            {
                logger.LogWarning(ex, "The banned accounts could not be loaded, so the server starts without any banned account.");
            }

            return new BannedPlayerAccounts(bannedPlayerAccountIds);
        }

        private static IEmailSender CreateEmailSender(ILogger<Program> logger)
        {
            SmtpSettings smtpSettings = SmtpSettings.FromAppSettings(ConfigurationManager.AppSettings);
            if (!smtpSettings.IsComplete)
            {
                logger.LogWarning("The mail settings are incomplete, so no verification email will be delivered.");
            }

            return new SmtpEmailSender(smtpSettings);
        }

        private static IAccessTokenSigner CreateAccessTokenSigner(ILogger<Program> logger)
        {
            byte[] signingKey = ReadSigningKey();
            if (signingKey.Length < HmacAccessTokenSigner.MinimumKeySizeInBytes)
            {
                logger.LogWarning(
                    "The variable {VariableName} does not hold a Base64 key of at least 32 bytes, so a temporary key signs the tokens.",
                    SigningKeyVariableName);
                signingKey = new byte[HmacAccessTokenSigner.MinimumKeySizeInBytes];
                using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
                {
                    randomNumberGenerator.GetBytes(signingKey);
                }
            }

            return new HmacAccessTokenSigner(signingKey);
        }

        private static byte[] ReadSigningKey()
        {
            byte[] signingKey = Array.Empty<byte>();
            string encodedKey = Environment.GetEnvironmentVariable(SigningKeyVariableName);
            if (!string.IsNullOrWhiteSpace(encodedKey))
            {
                try
                {
                    signingKey = Convert.FromBase64String(encodedKey.Trim());
                }
                catch (FormatException)
                {
                    signingKey = Array.Empty<byte>();
                }
            }

            return signingKey;
        }

        private static LeaderboardService ComposeLeaderboardService(IAccessTokenSigner tokenSigner)
        {
            IRankingRepository rankingRepository = new RankingRepository(ConnectionStringName);
            RankResolver rankResolver = new RankResolver();
            ViewLeaderboardUseCase useCase = new ViewLeaderboardUseCase(
                rankingRepository,
                rankResolver,
                () => new EntityFrameworkUnitOfWork(ConnectionStringName));
            AccountAccessPolicy accessPolicy = new AccountAccessPolicy(new Argon2PasswordHasher(), tokenSigner, new SystemClock());
            LeaderboardService leaderboardService = new LeaderboardService(accessPolicy, useCase);

            return leaderboardService;
        }

        private static LogInService ComposeLogInService(
            IEmailSender emailSender,
            IAccessTokenSigner tokenSigner,
            ILogger<LogInService> logger)
        {
            IClock clock = new SystemClock();
            Func<IUnitOfWork> unitOfWorkFactory = () => new EntityFrameworkUnitOfWork(ConnectionStringName);
            AccountAccessPolicy accessPolicy = new AccountAccessPolicy(new Argon2PasswordHasher(), tokenSigner, clock);
            VerificationCodeIssuer codeIssuer = new VerificationCodeIssuer(
                new RandomVerificationCodeGenerator(),
                new Sha256VerificationCodeHasher(),
                clock);
            VerificationCodeSender codeSender = new VerificationCodeSender(codeIssuer, emailSender, new VerificationEmailComposer());
            VerificationCodeChecker codeChecker = new VerificationCodeChecker(new Sha256VerificationCodeHasher(), clock);
            VerificationCodeRedeemer codeRedeemer = new VerificationCodeRedeemer(codeChecker, clock);
            LogInUseCase logInUseCase = new LogInUseCase(unitOfWorkFactory, accessPolicy, codeSender);
            VerifyTwoFactorLogInUseCase twoFactorLogInUseCase = new VerifyTwoFactorLogInUseCase(
                unitOfWorkFactory,
                accessPolicy,
                codeRedeemer);
            LogInService logInService = new LogInService(logInUseCase, twoFactorLogInUseCase, logger);

            return logInService;
        }

        private static PlayerPresenceOrchestrator ComposePlayerPresenceOrchestrator(
            IAccessTokenSigner tokenSigner,
            PlayerPresenceAnnouncer announcer)
        {
            IClock clock = new SystemClock();
            Func<IUnitOfWork> unitOfWorkFactory = () => new EntityFrameworkUnitOfWork(ConnectionStringName);
            AccountAccessPolicy accessPolicy = new AccountAccessPolicy(new Argon2PasswordHasher(), tokenSigner, clock);
            PlayerPresenceOrchestrator presenceOrchestrator = new PlayerPresenceOrchestrator(unitOfWorkFactory, accessPolicy, announcer);

            return presenceOrchestrator;
        }

        private static SendMessageUseCase ComposeSendMessageUseCase(
            OnlinePlayers<IChatMessageCallback> chatOnlinePlayers,
            ChatHistory chatHistory,
            AccountAccessPolicy chatAccessPolicy)
        {
            Func<IUnitOfWork> unitOfWorkFactory = () => new EntityFrameworkUnitOfWork(ConnectionStringName);
            ChatMessageAnnouncer chatMessageAnnouncer = new ChatMessageAnnouncer(chatOnlinePlayers);

            return new SendMessageUseCase(unitOfWorkFactory, chatHistory, chatMessageAnnouncer, chatAccessPolicy);
        }

        private static SignUpService ComposeSignUpService(IEmailSender emailSender, ILogger<SignUpService> logger)
        {
            IClock clock = new SystemClock();
            Func<IUnitOfWork> unitOfWorkFactory = () => new EntityFrameworkUnitOfWork(ConnectionStringName);
            AccountRegistrar accountRegistrar = new AccountRegistrar(new Argon2PasswordHasher(), clock);
            VerificationCodeIssuer codeIssuer = new VerificationCodeIssuer(
                new RandomVerificationCodeGenerator(),
                new Sha256VerificationCodeHasher(),
                clock);
            VerificationCodeSender codeSender = new VerificationCodeSender(codeIssuer, emailSender, new VerificationEmailComposer());
            VerificationCodeChecker codeChecker = new VerificationCodeChecker(new Sha256VerificationCodeHasher(), clock);
            VerificationCodeRedeemer codeRedeemer = new VerificationCodeRedeemer(codeChecker, clock);
            SignUpUseCase signUpUseCase = new SignUpUseCase(unitOfWorkFactory, accountRegistrar, codeSender);
            EmailVerificationUseCase emailVerificationUseCase = new EmailVerificationUseCase(
                unitOfWorkFactory,
                codeRedeemer,
                codeSender);
            SignUpService signUpService = new SignUpService(signUpUseCase, emailVerificationUseCase, logger);

            return signUpService;
        }

        private static PlayerProfileService ComposePlayerProfileService(
            IAccessTokenSigner tokenSigner,
            PlayerPresenceAnnouncer presenceAnnouncer,
            ILogger<PlayerProfileService> logger)
        {
            Func<IUnitOfWork> unitOfWorkFactory = () => new EntityFrameworkUnitOfWork(ConnectionStringName);
            AccountAccessPolicy accessPolicy = new AccountAccessPolicy(new Argon2PasswordHasher(), tokenSigner, new SystemClock());
            ViewPlayerProfileUseCase viewUseCase = new ViewPlayerProfileUseCase(
                unitOfWorkFactory,
                accessPolicy,
                new RankingRepository(ConnectionStringName));
            string pictureFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ProfilePictureFolderName);
            EditPlayerProfileUseCase editUseCase = new EditPlayerProfileUseCase(
                unitOfWorkFactory,
                accessPolicy,
                new FileProfilePictureStorage(pictureFolderPath),
                presenceAnnouncer);
            PlayerProfileService playerProfileService = new PlayerProfileService(viewUseCase, editUseCase, logger);

            return playerProfileService;
        }

        private static AccountSettingsService ComposeAccountSettingsService(
            IEmailSender emailSender,
            IAccessTokenSigner tokenSigner,
            ILogger<AccountSettingsService> logger)
        {
            IClock clock = new SystemClock();
            Func<IUnitOfWork> unitOfWorkFactory = () => new EntityFrameworkUnitOfWork(ConnectionStringName);
            AccountAccessPolicy accessPolicy = new AccountAccessPolicy(new Argon2PasswordHasher(), tokenSigner, clock);
            VerificationCodeIssuer codeIssuer = new VerificationCodeIssuer(
                new RandomVerificationCodeGenerator(),
                new Sha256VerificationCodeHasher(),
                clock);
            VerificationCodeSender codeSender = new VerificationCodeSender(codeIssuer, emailSender, new VerificationEmailComposer());
            VerificationCodeChecker codeChecker = new VerificationCodeChecker(new Sha256VerificationCodeHasher(), clock);
            VerificationCodeRedeemer codeRedeemer = new VerificationCodeRedeemer(codeChecker, clock);
            AccountSettingsUseCase settingsUseCase = new AccountSettingsUseCase(unitOfWorkFactory, accessPolicy, codeSender);
            ConfirmAccountChangeUseCase confirmationUseCase = new ConfirmAccountChangeUseCase(
                unitOfWorkFactory,
                accessPolicy,
                codeRedeemer);
            AccountSettingsService accountSettingsService = new AccountSettingsService(settingsUseCase, confirmationUseCase, logger);

            return accountSettingsService;
        }
    }
}
