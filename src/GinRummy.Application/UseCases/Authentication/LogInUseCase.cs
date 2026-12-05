using System;
using System.Globalization;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.Accounts.Credentials;
using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.LogIn;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Authentication
{
    public class LogInUseCase : ILogInUseCase
    {
        private const string GuestNamePrefix = "Guest_";
        private const int FirstGuestNumber = 1000;
        private const int GuestNumberLimit = 10000;

        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly VerificationCodeSender _codeSender;

        public LogInUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountAccessPolicy accessPolicy,
            VerificationCodeSender codeSender)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _codeSender = codeSender ?? throw new ArgumentNullException(nameof(codeSender));
        }

        public LogInSummary LogIn(string email, string password)
        {
            LogInSummary logInSummary;
            if (!TypedFieldValidator.AreTyped(email, password))
            {
                logInSummary = LogInSummary.ForRejected(ValidateFieldsResult.RequiredField);
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(email, password))
            {
                logInSummary = LogInSummary.ForRejected(ValidateFieldsResult.DisallowedCharacters);
            }
            else
            {
                logInSummary = LogInWithCredentials(email, password);
            }

            return logInSummary;
        }

        public GuestAccess LogInAsGuest()
        {
            string temporalDisplayName = GuestNamePrefix
                + new SecureRandom().Next(FirstGuestNumber, GuestNumberLimit).ToString(CultureInfo.InvariantCulture);
            GuestSession guest = _accessPolicy.CreateGuestSession(temporalDisplayName);
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                unitOfWork.GuestSessionRepository.Add(guest);
                unitOfWork.Commit();
            }

            return new GuestAccess(guest, _accessPolicy.GrantGuestAccess(guest));
        }

        private LogInSummary LogInWithCredentials(string email, string password)
        {
            LogInSummary logInSummary;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByEmail(PlayerAccount.NormalizeEmail(email));
                if (!_accessPolicy.AreCredentialsValid(account, password))
                {
                    logInSummary = LogInSummary.ForRejected(CheckCredentialsResult.InvalidCredentials);
                }
                else
                {
                    logInSummary = _accessPolicy.FindAccessRejection(account,
                            unitOfWork.ModerationRepository.FindPermanentBanOf(account.PlayerAccountId))
                        ?? AdmitAccount(unitOfWork, account);
                    logInSummary.RegisterValidCredentials();
                }
            }

            return logInSummary;
        }

        private LogInSummary AdmitAccount(IUnitOfWork unitOfWork, PlayerAccount account)
        {
            LogInSummary logInSummary;
            if (!account.IsTwoFactorEnabled)
            {
                AccessToken accessToken = _accessPolicy.GrantAccess(account);
                unitOfWork.Commit();
                logInSummary = LogInSummary.ForSignedIn(account, accessToken);
            }
            else if (!_codeSender.CanSend(unitOfWork, account, VerificationPurpose.TwoFactorLogin))
            {
                logInSummary = LogInSummary.ForRejected(CheckSendLimitResult.ResendLimitReached);
            }
            else
            {
                logInSummary = StartTwoFactor(unitOfWork, account);
            }

            return logInSummary;
        }

        private LogInSummary StartTwoFactor(IUnitOfWork unitOfWork, PlayerAccount account)
        {
            SendEmailResult sendEmailResult = _codeSender.Send(unitOfWork, account, VerificationPurpose.TwoFactorLogin);
            unitOfWork.Commit();
            if (sendEmailResult == SendEmailResult.Failed)
            {
                throw new VerificationEmailNotSentException("The code of the second factor could not be emailed.");
            }

            return LogInSummary.ForPendingTwoFactor(account);
        }
    }
}
