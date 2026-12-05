using System;
using System.ServiceModel;

using GinRummy.Application.Ports.AccountProtection;
using GinRummy.Contracts.DataContracts.AccountProtection;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.AccountProtection;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.AccountChanges;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Services.Services.Shared;
using Microsoft.Extensions.Logging;
using AccountChangeStatus = GinRummy.Contracts.DataContracts.AccountProtection.AccountChangeStatus;

namespace GinRummy.Services.Services.AccountProtection
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class AccountSettingsService : IAccountSettingsService
    {
        private readonly IAccountSettingsUseCase _accountSettingsUseCase;
        private readonly IConfirmAccountChangeUseCase _confirmAccountChangeUseCase;
        private readonly ILogger<AccountSettingsService> _logger;

        public AccountSettingsService(
            IAccountSettingsUseCase accountSettingsUseCase,
            IConfirmAccountChangeUseCase confirmAccountChangeUseCase,
            ILogger<AccountSettingsService> logger)
        {
            _accountSettingsUseCase = accountSettingsUseCase ?? throw new ArgumentNullException(nameof(accountSettingsUseCase));
            _confirmAccountChangeUseCase = confirmAccountChangeUseCase
                ?? throw new ArgumentNullException(nameof(confirmAccountChangeUseCase));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public AccountSettingsDetails GetAccountSettings(string accessToken)
        {
            PlayerAccount account = RunInSession(() => _accountSettingsUseCase.GetAccountSettings(accessToken));

            return new AccountSettingsDetails
            {
                Email = account.Email,
                IsTwoFactorEnabled = account.IsTwoFactorEnabled,
                IsChatFilterEnabled = account.PlayerPreferences.IsChatFilterEnabled
            };
        }

        public AccountChangeOutcome RequestTwoFactorActivation(string accessToken)
        {
            return RunAccountChange(() => _accountSettingsUseCase.RequestTwoFactorActivation(accessToken));
        }

        public AccountChangeOutcome ConfirmTwoFactorActivation(string accessToken, string verificationCode)
        {
            return RunAccountChange(() => _confirmAccountChangeUseCase.ConfirmTwoFactorActivation(accessToken, verificationCode));
        }

        public AccountChangeOutcome DisableTwoFactor(string accessToken, string password)
        {
            return RunAccountChange(() => _accountSettingsUseCase.DisableTwoFactor(accessToken, password));
        }

        public AccountChangeOutcome RequestPasswordChange(string accessToken, string currentPassword, string newPassword)
        {
            return RunAccountChange(() => _accountSettingsUseCase.RequestPasswordChange(accessToken, currentPassword, newPassword));
        }

        public AccountChangeOutcome ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode)
        {
            return RunAccountChange(() => _confirmAccountChangeUseCase.ConfirmPasswordChange(accessToken, newPassword, verificationCode));
        }

        public AccountChangeOutcome RequestEmailChange(string accessToken, string newEmail)
        {
            return RunAccountChange(() => _accountSettingsUseCase.RequestEmailChange(accessToken, newEmail));
        }

        public AccountChangeOutcome ConfirmEmailChange(string accessToken, string newEmail, string verificationCode)
        {
            return RunAccountChange(() => _confirmAccountChangeUseCase.ConfirmEmailChange(accessToken, newEmail, verificationCode));
        }

        public void ChangeChatFilter(string accessToken, bool isChatFilterEnabled)
        {
            RunInSession(() => _accountSettingsUseCase.ChangeChatFilter(accessToken, isChatFilterEnabled));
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
