using System;

using GinRummy.Application.Ports.AccountProtection;
using GinRummy.Domain;
using GinRummy.Domain.Entities.AccountProtection;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.AccountProtection
{
    public class AccountSettingsUseCase : IAccountSettingsPort
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly VerificationCodeSender _codeSender;

        public AccountSettingsUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountAccessPolicy accessPolicy,
            VerificationCodeSender codeSender)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _codeSender = codeSender ?? throw new ArgumentNullException(nameof(codeSender));
        }

        public PlayerAccount GetAccountSettings(string accessToken)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            PlayerAccount account;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                account = unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId);
            }

            return account;
        }

        public AccountChangeResult RequestTwoFactorActivation(string accessToken)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            AccountChangeResult result;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId);
                result = SendCode(unitOfWork, account, VerificationPurpose.TwoFactorSetup, account.Email);
            }

            return result;
        }

        public AccountChangeResult DisableTwoFactor(string accessToken, string password)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            AccountChangeResult result = AccountChangeResult.ForRejected(AccountChangeStatus.RequiredField);
            if (TypedFieldValidator.AreTyped(password))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    PlayerAccount account = unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId);
                    result = DisableTwoFactor(unitOfWork, account, password);
                }
            }

            return result;
        }

        public AccountChangeResult RequestPasswordChange(string accessToken, string currentPassword, string newPassword)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            AccountChangeResult result = AccountChangeResult.ForRejected(AccountChangeStatus.RequiredField);
            if (TypedFieldValidator.AreTyped(currentPassword, newPassword))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    PlayerAccount account = unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId);
                    result = RequestPasswordChange(unitOfWork, account, currentPassword, newPassword);
                }
            }

            return result;
        }

        public AccountChangeResult RequestEmailChange(string accessToken, string newEmail)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            AccountChangeResult result;
            if (!TypedFieldValidator.AreTyped(newEmail))
            {
                result = AccountChangeResult.ForRejected(AccountChangeStatus.RequiredField);
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(newEmail))
            {
                result = AccountChangeResult.ForRejected(AccountChangeStatus.DisallowedCharacters);
            }
            else if (PlayerAccount.GetUnmetEmailRequirements(newEmail).Count > 0)
            {
                result = AccountChangeResult.ForRejected(AccountChangeStatus.InvalidEmailFormat);
            }
            else
            {
                result = RequestEmailChange(playerAccountId, PlayerAccount.NormalizeEmail(newEmail));
            }

            return result;
        }

        public void ChangeChatFilter(string accessToken, bool isChatFilterEnabled)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                unitOfWork.PlayerPreferences.FindById(playerAccountId).ChangeChatFilter(isChatFilterEnabled);
                unitOfWork.Commit();
            }
        }

        private AccountChangeResult DisableTwoFactor(IUnitOfWork unitOfWork, PlayerAccount account, string password)
        {
            AccountChangeResult result = AccountChangeResult.ForRejected(AccountChangeStatus.InvalidCredentials);
            if (_accessPolicy.AreCredentialsValid(account, password))
            {
                account.DisableTwoFactor();
                unitOfWork.Commit();
                result = AccountChangeResult.ForDone();
            }

            return result;
        }

        // Both passwords are checked before the code is sent, so a mistake is reported before any email leaves.
        private AccountChangeResult RequestPasswordChange(
            IUnitOfWork unitOfWork,
            PlayerAccount account,
            string currentPassword,
            string newPassword)
        {
            AccountChangeResult result;
            AccountChangeStatus passwordRejection = _accessPolicy.FindNewPasswordRejection(account, newPassword);
            if (!_accessPolicy.AreCredentialsValid(account, currentPassword))
            {
                result = AccountChangeResult.ForRejected(AccountChangeStatus.InvalidCredentials);
            }
            else if (passwordRejection != AccountChangeStatus.Done)
            {
                result = AccountChangeResult.ForRejected(passwordRejection);
            }
            else
            {
                result = SendCode(unitOfWork, account, VerificationPurpose.PasswordChange, account.Email);
            }

            return result;
        }

        private AccountChangeResult RequestEmailChange(int playerAccountId, string normalizedEmail)
        {
            AccountChangeResult result = AccountChangeResult.ForRejected(AccountChangeStatus.EmailAlreadyRegistered);
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                if (unitOfWork.PlayerAccounts.FindByEmail(normalizedEmail) == null)
                {
                    PlayerAccount account = unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId);
                    result = SendCode(unitOfWork, account, VerificationPurpose.EmailChange, normalizedEmail);
                }
            }

            return result;
        }

        // The code of an email change goes to the new address, because that is the address it proves.
        private AccountChangeResult SendCode(IUnitOfWork unitOfWork, PlayerAccount account, VerificationPurpose purpose, string address)
        {
            AccountChangeResult result = AccountChangeResult.ForDone();
            TimeSpan wait = _codeSender.FindSendWait(unitOfWork, account, purpose);
            if (wait > TimeSpan.Zero)
            {
                result = AccountChangeResult.ForLimitReached(wait);
            }
            else
            {
                EmailDeliveryStatus deliveryStatus = (purpose == VerificationPurpose.EmailChange)
                    ? _codeSender.SendToNewEmail(unitOfWork, account, address)
                    : _codeSender.Send(unitOfWork, account, purpose);
                unitOfWork.Commit();
                if (deliveryStatus == EmailDeliveryStatus.Failed)
                {
                    throw new VerificationEmailNotSentException("The code of the account change could not be emailed.");
                }
            }

            return result;
        }
    }
}
