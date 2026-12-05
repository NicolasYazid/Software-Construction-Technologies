using System;

using GinRummy.Application.Ports.AccountProtection;
using GinRummy.Domain.Entities.Accounts.AccountChanges;
using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.AccountProtection
{
    // The attempts of a rejected code are saved too, so every confirmation commits whatever its code turned out to be.
    public class ConfirmAccountChangeUseCase : IConfirmAccountChangeUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly VerificationCodeRedeemer _codeRedeemer;

        public ConfirmAccountChangeUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountAccessPolicy accessPolicy,
            VerificationCodeRedeemer codeRedeemer)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _codeRedeemer = codeRedeemer ?? throw new ArgumentNullException(nameof(codeRedeemer));
        }

        public ChangeAccountSummary ConfirmTwoFactorActivation(string accessToken, string verificationCode)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChangeAccountResult changeAccountResult = ChangeAccountResult.RequiredField;
            if (TypedFieldValidator.AreTyped(verificationCode))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    VerificationCode storedCode = unitOfWork.VerificationCodeRepository.FindMostRecent(
                        playerAccountId,
                        VerificationPurpose.TwoFactorSetup);
                    changeAccountResult = RedeemCode(unitOfWork, storedCode, verificationCode);
                    if (changeAccountResult == ChangeAccountResult.Done)
                    {
                        unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId).EnableTwoFactor();
                    }

                    unitOfWork.Commit();
                }
            }

            return ToResult(changeAccountResult);
        }

        // The new password is checked before the code is spent, so a weak password does not waste the code.
        public ChangeAccountSummary ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChangeAccountResult changeAccountResult = ChangeAccountResult.RequiredField;
            if (TypedFieldValidator.AreTyped(newPassword, verificationCode))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                    changeAccountResult = _accessPolicy.FindNewPasswordRejection(account, newPassword);
                    if (changeAccountResult == ChangeAccountResult.Done)
                    {
                        changeAccountResult = ReplacePassword(unitOfWork, account, newPassword, verificationCode);
                    }
                }
            }

            return ToResult(changeAccountResult);
        }

        public ChangeAccountSummary ConfirmEmailChange(string accessToken, string newEmail, string verificationCode)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChangeAccountResult changeAccountResult = ChangeAccountResult.RequiredField;
            if (TypedFieldValidator.AreTyped(newEmail, verificationCode))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    changeAccountResult = ChangeEmail(
                        unitOfWork,
                        playerAccountId,
                        PlayerAccount.NormalizeEmail(newEmail),
                        verificationCode);
                }
            }

            return ToResult(changeAccountResult);
        }

        private ChangeAccountResult ReplacePassword(IUnitOfWork unitOfWork, PlayerAccount account, string newPassword, string typedCode)
        {
            VerificationCode storedCode = unitOfWork.VerificationCodeRepository.FindMostRecent(
                account.PlayerAccountId,
                VerificationPurpose.PasswordChange);
            ChangeAccountResult changeAccountResult = RedeemCode(unitOfWork, storedCode, typedCode);
            if (changeAccountResult == ChangeAccountResult.Done)
            {
                _accessPolicy.ReplacePassword(account, newPassword);
            }

            unitOfWork.Commit();

            return changeAccountResult;
        }

        // A code proves only the address it was emailed to, so a code sent to another address counts as incorrect.
        private ChangeAccountResult ChangeEmail(IUnitOfWork unitOfWork, int playerAccountId, string normalizedEmail, string typedCode)
        {
            VerificationCode storedCode = unitOfWork.VerificationCodeRepository.FindMostRecent(playerAccountId,
                VerificationPurpose.EmailChange);
            Email sentEmail = (storedCode != null)
                ? unitOfWork.VerificationCodeRepository.FindEmailOf(storedCode.VerificationCodeId)
                : null;
            ChangeAccountResult changeAccountResult;
            if (storedCode == null)
            {
                changeAccountResult = ChangeAccountResult.CodeExpired;
            }
            else if ((sentEmail == null) || (sentEmail.DestinationAddress != normalizedEmail))
            {
                changeAccountResult = ChangeAccountResult.CodeIncorrect;
            }
            else if (unitOfWork.PlayerAccountRepository.FindByEmail(normalizedEmail) != null)
            {
                changeAccountResult = ChangeAccountResult.EmailAlreadyRegistered;
            }
            else
            {
                changeAccountResult = RedeemCode(unitOfWork, storedCode, typedCode);
                if (changeAccountResult == ChangeAccountResult.Done)
                {
                    unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId).ChangeEmail(normalizedEmail);
                }

                unitOfWork.Commit();
            }

            return changeAccountResult;
        }

        private ChangeAccountResult RedeemCode(IUnitOfWork unitOfWork, VerificationCode storedCode, string typedCode)
        {
            CheckVerificationCodeResult checkVerificationCodeResult = CheckVerificationCodeResult.Expired;
            if (storedCode != null)
            {
                checkVerificationCodeResult = _codeRedeemer.Redeem(unitOfWork.VerificationCodeRepository, storedCode, typedCode);
            }

            return MapCheckResult(checkVerificationCodeResult);
        }

        private static ChangeAccountSummary ToResult(ChangeAccountResult changeAccountResult)
        {
            return (changeAccountResult == ChangeAccountResult.Done)
                ? ChangeAccountSummary.ForDone()
                : ChangeAccountSummary.ForRejected(changeAccountResult);
        }

        private static ChangeAccountResult MapCheckResult(CheckVerificationCodeResult checkVerificationCodeResult)
        {
            ChangeAccountResult changeAccountResult;
            switch (checkVerificationCodeResult)
            {
                case CheckVerificationCodeResult.Valid:
                    changeAccountResult = ChangeAccountResult.Done;
                    break;
                case CheckVerificationCodeResult.InvalidFormat:
                    changeAccountResult = ChangeAccountResult.CodeInvalidFormat;
                    break;
                case CheckVerificationCodeResult.AlreadyUsed:
                    changeAccountResult = ChangeAccountResult.CodeAlreadyUsed;
                    break;
                case CheckVerificationCodeResult.Expired:
                    changeAccountResult = ChangeAccountResult.CodeExpired;
                    break;
                case CheckVerificationCodeResult.TooManyAttempts:
                    changeAccountResult = ChangeAccountResult.CodeTooManyAttempts;
                    break;
                default:
                    changeAccountResult = ChangeAccountResult.CodeIncorrect;
                    break;
            }

            return changeAccountResult;
        }
    }
}
