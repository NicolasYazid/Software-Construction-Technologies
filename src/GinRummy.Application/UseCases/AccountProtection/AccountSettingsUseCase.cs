using System;

using GinRummy.Application.Ports.AccountProtection;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.AccountChanges;
using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.AccountProtection
{
    public class AccountSettingsUseCase : IAccountSettingsUseCase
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
                account = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
            }

            return account;
        }

        public ChangeAccountSummary RequestTwoFactorActivation(string accessToken)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChangeAccountSummary changeAccountSummary;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                changeAccountSummary = SendCode(unitOfWork, account, VerificationPurpose.TwoFactorSetup, account.Email);
            }

            return changeAccountSummary;
        }

        public ChangeAccountSummary DisableTwoFactor(string accessToken, string password)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChangeAccountSummary changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.RequiredField);
            if (TypedFieldValidator.AreTyped(password))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                    changeAccountSummary = DisableTwoFactor(unitOfWork, account, password);
                }
            }

            return changeAccountSummary;
        }

        public ChangeAccountSummary RequestPasswordChange(string accessToken, string currentPassword, string newPassword)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChangeAccountSummary changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.RequiredField);
            if (TypedFieldValidator.AreTyped(currentPassword, newPassword))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                    changeAccountSummary = RequestPasswordChange(unitOfWork, account, currentPassword, newPassword);
                }
            }

            return changeAccountSummary;
        }

        public ChangeAccountSummary RequestEmailChange(string accessToken, string newEmail)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChangeAccountSummary changeAccountSummary;
            if (!TypedFieldValidator.AreTyped(newEmail))
            {
                changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.RequiredField);
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(newEmail))
            {
                changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.DisallowedCharacters);
            }
            else if (PlayerAccount.GetUnmetEmailRequirements(newEmail).Count > 0)
            {
                changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.InvalidEmailFormat);
            }
            else
            {
                changeAccountSummary = RequestEmailChange(playerAccountId, PlayerAccount.NormalizeEmail(newEmail));
            }

            return changeAccountSummary;
        }

        public void ChangeChatFilter(string accessToken, bool isChatFilterEnabled)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                unitOfWork.PlayerPreferencesRepository.FindById(playerAccountId).ChangeChatFilter(isChatFilterEnabled);
                unitOfWork.Commit();
            }
        }

        private ChangeAccountSummary DisableTwoFactor(IUnitOfWork unitOfWork, PlayerAccount account, string password)
        {
            ChangeAccountSummary changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.InvalidCredentials);
            if (_accessPolicy.AreCredentialsValid(account, password))
            {
                account.DisableTwoFactor();
                unitOfWork.Commit();
                changeAccountSummary = ChangeAccountSummary.ForDone();
            }

            return changeAccountSummary;
        }

        // Both passwords are checked before the code is sent, so a mistake is reported before any email leaves.
        private ChangeAccountSummary RequestPasswordChange(
            IUnitOfWork unitOfWork,
            PlayerAccount account,
            string currentPassword,
            string newPassword)
        {
            ChangeAccountSummary changeAccountSummary;
            ChangeAccountResult changeAccountResult = _accessPolicy.FindNewPasswordRejection(account, newPassword);
            if (!_accessPolicy.AreCredentialsValid(account, currentPassword))
            {
                changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.InvalidCredentials);
            }
            else if (changeAccountResult != ChangeAccountResult.Done)
            {
                changeAccountSummary = ChangeAccountSummary.ForRejected(changeAccountResult);
            }
            else
            {
                changeAccountSummary = SendCode(unitOfWork, account, VerificationPurpose.PasswordChange, account.Email);
            }

            return changeAccountSummary;
        }

        private ChangeAccountSummary RequestEmailChange(int playerAccountId, string normalizedEmail)
        {
            ChangeAccountSummary changeAccountSummary = ChangeAccountSummary.ForRejected(ChangeAccountResult.EmailAlreadyRegistered);
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                if (unitOfWork.PlayerAccountRepository.FindByEmail(normalizedEmail) == null)
                {
                    PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                    changeAccountSummary = SendCode(unitOfWork, account, VerificationPurpose.EmailChange, normalizedEmail);
                }
            }

            return changeAccountSummary;
        }

        // The code of an email change goes to the new address, because that is the address it proves.
        private ChangeAccountSummary SendCode(IUnitOfWork unitOfWork, PlayerAccount account, VerificationPurpose purpose, string address)
        {
            ChangeAccountSummary changeAccountSummary = ChangeAccountSummary.ForDone();
            TimeSpan wait = _codeSender.FindSendWait(unitOfWork, account, purpose);
            if (wait > TimeSpan.Zero)
            {
                changeAccountSummary = ChangeAccountSummary.ForLimitReached(wait);
            }
            else
            {
                SendEmailResult sendEmailResult = (purpose == VerificationPurpose.EmailChange)
                    ? _codeSender.SendToNewEmail(unitOfWork, account, address)
                    : _codeSender.Send(unitOfWork, account, purpose);
                unitOfWork.Commit();
                if (sendEmailResult == SendEmailResult.Failed)
                {
                    throw new VerificationEmailNotSentException("The code of the account change could not be emailed.");
                }
            }

            return changeAccountSummary;
        }
    }
}
