using System;
using System.ServiceModel;

using GinRummy.Application.Ports.AccountProtection;
using GinRummy.Contracts.DataContracts.AccountProtection;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.AccountProtection;
using GinRummy.Domain;
using GinRummy.Domain.Entities.AccountProtection;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Services.Services.Shared;
using Microsoft.Extensions.Logging;

using AccountChangeStatus = GinRummy.Contracts.DataContracts.AccountProtection.AccountChangeStatus;

namespace GinRummy.Services.Services.AccountProtection
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class AccountSettingsService : IAccountSettingsService
    {
        private readonly IAccountSettingsPort _accountSettingsPort;
        private readonly IAccountChangeConfirmationPort _confirmationPort;
        private readonly ILogger<AccountSettingsService> _logger;

        public AccountSettingsService(
            IAccountSettingsPort accountSettingsPort,
            IAccountChangeConfirmationPort confirmationPort,
            ILogger<AccountSettingsService> logger)
        {
            _accountSettingsPort = accountSettingsPort ?? throw new ArgumentNullException(nameof(accountSettingsPort));
            _confirmationPort = confirmationPort ?? throw new ArgumentNullException(nameof(confirmationPort));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public AccountSettingsDetails GetAccountSettings(string accessToken)
        {
            PlayerAccount account = RunInSession(() => _accountSettingsPort.GetAccountSettings(accessToken));

            return new AccountSettingsDetails
            {
                Email = account.Email,
                IsTwoFactorEnabled = account.IsTwoFactorEnabled,
                IsChatFilterEnabled = account.PlayerPreferences.IsChatFilterEnabled
            };
        }

        public AccountChangeOutcome RequestTwoFactorActivation(string accessToken)
        {
            return RunAccountChange(() => _accountSettingsPort.RequestTwoFactorActivation(accessToken));
        }

        public AccountChangeOutcome ConfirmTwoFactorActivation(string accessToken, string verificationCode)
        {
            return RunAccountChange(() => _confirmationPort.ConfirmTwoFactorActivation(accessToken, verificationCode));
        }

        public AccountChangeOutcome DisableTwoFactor(string accessToken, string password)
        {
            return RunAccountChange(() => _accountSettingsPort.DisableTwoFactor(accessToken, password));
        }

        public AccountChangeOutcome RequestPasswordChange(string accessToken, string currentPassword, string newPassword)
        {
            return RunAccountChange(() => _accountSettingsPort.RequestPasswordChange(accessToken, currentPassword, newPassword));
        }

        public AccountChangeOutcome ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode)
        {
            return RunAccountChange(() => _confirmationPort.ConfirmPasswordChange(accessToken, newPassword, verificationCode));
        }

        public AccountChangeOutcome RequestEmailChange(string accessToken, string newEmail)
        {
            return RunAccountChange(() => _accountSettingsPort.RequestEmailChange(accessToken, newEmail));
        }

        public AccountChangeOutcome ConfirmEmailChange(string accessToken, string newEmail, string verificationCode)
        {
            return RunAccountChange(() => _confirmationPort.ConfirmEmailChange(accessToken, newEmail, verificationCode));
        }

        public void ChangeChatFilter(string accessToken, bool isChatFilterEnabled)
        {
            RunInSession(() => _accountSettingsPort.ChangeChatFilter(accessToken, isChatFilterEnabled));
        }

        private AccountChangeOutcome RunAccountChange(Func<ChangeAccountSummary> accountChange)
        {
            ChangeAccountSummary changeAccountSummary = RunInSession(accountChange);
            if (changeAccountSummary.ChangeAccountResult != ChangeAccountResult.Done)
            {
                _logger.LogInformation("An account change was refused as {ChangeAccountResult}.", changeAccountSummary.ChangeAccountResult);
            }

            return new AccountChangeOutcome
            {
                Status = (AccountChangeStatus)Enum.Parse(typeof(AccountChangeStatus), changeAccountSummary.ChangeAccountResult.ToString()),
                RetryAfterSeconds = (int)Math.Ceiling(changeAccountSummary.RetryAfter.TotalSeconds)
            };
        }

        private TResult RunInSession<TResult>(Func<TResult> request)
        {
            TResult result = default(TResult);
            RunInSession(() => { result = request(); });

            return result;
        }

        // An expired session and an email that could not leave are the only failures the client cannot fix on the screen.
        private void RunInSession(Action request)
        {
            try
            {
                request();
            }
            catch (InvalidAccessTokenException ex)
            {
                _logger.LogWarning(ex, "A client tried to change an account with an access token that is not valid.");
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.SessionExpired);
            }
            catch (VerificationEmailNotSentException ex)
            {
                _logger.LogError(ex, "The code of an account change could not be emailed.");
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.CodeNotSent);
            }
        }
    }
}
