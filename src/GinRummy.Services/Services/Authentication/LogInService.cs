using System;
using System.ServiceModel;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.LogIn;
using GinRummy.Services.Mappers.Authentication;
using GinRummy.Services.Services.Shared;
using Microsoft.Extensions.Logging;

namespace GinRummy.Services.Services.Authentication
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class LogInService : ILogInService
    {
        private readonly ILogInUseCase _logInUseCase;
        private readonly IVerifyTwoFactorLogInUseCase _verifyTwoFactorLogInUseCase;
        private readonly ILogger<LogInService> _logger;

        public LogInService(
            ILogInUseCase logInUseCase,
            IVerifyTwoFactorLogInUseCase verifyTwoFactorLogInUseCase,
            ILogger<LogInService> logger)
        {
            _logInUseCase = logInUseCase ?? throw new ArgumentNullException(nameof(logInUseCase));
            _verifyTwoFactorLogInUseCase = verifyTwoFactorLogInUseCase
                ?? throw new ArgumentNullException(nameof(verifyTwoFactorLogInUseCase));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public LogInOutcome LogIn(string email, string password)
        {
            LogInOutcome outcome;
            try
            {
                LogInSummary logInSummary = _logInUseCase.LogIn(email, password);
                LogLogInResult(logInSummary, email);
                outcome = LogInOutcomeMapper.MapToLogInOutcome(logInSummary);
            }
            catch (VerificationEmailNotSentException ex)
            {
                _logger.LogError(ex, "The code of the second factor could not be emailed.");
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.CodeNotSent);
            }

            return outcome;
        }

        public LogInOutcome LogInAsGuest()
        {
            GuestAccess guestAccess = _logInUseCase.LogInAsGuest();
            _logger.LogInformation("Guest {GuestSessionId} entered the lobby.", guestAccess.Guest.GuestSessionId);

            return LogInOutcomeMapper.MapToGuestOutcome(guestAccess);
        }

        public LogInOutcome VerifyLogInByTwoFactorAuthentication(string email, string verificationCode)
        {
            LogInSummary logInSummary = _verifyTwoFactorLogInUseCase.VerifyTwoFactorLogIn(email, verificationCode);
            LogLogInResult(logInSummary, email);

            return LogInOutcomeMapper.MapToLogInOutcome(logInSummary);
        }

        private void LogLogInResult(LogInSummary logInSummary, string email)
        {
            LogInStatus logInStatus = LogInOutcomeMapper.MapToLogInStatus(logInSummary);
            switch (logInStatus)
            {
                case LogInStatus.Accepted:
                    LogAcceptedLogIn(logInSummary);
                    break;
                case LogInStatus.DisallowedCharacters:
                    _logger.LogWarning(
                        "A sign-in from {Caller} arrived with characters that are not allowed.",
                        CallerAddressCommon.DescribeCaller());
                    break;
                case LogInStatus.RequiredField:
                case LogInStatus.EmailNotVerified:
                case LogInStatus.AccountBanned:
                    _logger.LogInformation("A sign-in was refused as {LogInStatus}.", logInStatus);
                    break;
                default:
                    _logger.LogWarning("A sign-in with the email {Email} was refused as {LogInStatus}.", email, logInStatus);
                    break;
            }
        }

        private void LogAcceptedLogIn(LogInSummary logInSummary)
        {
            if (logInSummary.IsTwoFactorRequired)
            {
                _logger.LogInformation(
                    "Player {PlayerAccountId} was emailed the code of the second factor.",
                    logInSummary.Account.PlayerAccountId);
            }
            else
            {
                _logger.LogInformation(
                    "Player {PlayerAccountId} signed in with a token that expires at {ExpiresAt}.",
                    logInSummary.Account.PlayerAccountId,
                    logInSummary.AccessToken.ExpiresAt);
            }
        }
    }
}
