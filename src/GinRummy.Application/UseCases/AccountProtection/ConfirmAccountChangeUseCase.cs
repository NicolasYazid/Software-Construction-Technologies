using System;

using GinRummy.Application.Ports.AccountProtection;
using GinRummy.Domain.Entities.AccountProtection;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.AccountProtection
{
    // The attempts of a rejected code are saved too, so every confirmation commits whatever its code turned out to be.
    public class ConfirmAccountChangeUseCase : IAccountChangeConfirmationPort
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

        public AccountChangeResult ConfirmTwoFactorActivation(string accessToken, string verificationCode)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            AccountChangeStatus status = AccountChangeStatus.RequiredField;
            if (TypedFieldValidator.AreTyped(verificationCode))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    VerificationCode storedCode = unitOfWork.VerificationCodes.FindMostRecent(
                        playerAccountId,
                        VerificationPurpose.TwoFactorSetup);
                    status = RedeemCode(unitOfWork, storedCode, verificationCode);
                    if (status == AccountChangeStatus.Done)
                    {
                        unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId).EnableTwoFactor();
                    }

                    unitOfWork.Commit();
                }
            }

            return ToResult(status);
        }

        // The new password is checked before the code is spent, so a weak password does not waste the code.
        public AccountChangeResult ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            AccountChangeStatus status = AccountChangeStatus.RequiredField;
            if (TypedFieldValidator.AreTyped(newPassword, verificationCode))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    PlayerAccount account = unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId);
                    status = _accessPolicy.FindNewPasswordRejection(account, newPassword);
                    if (status == AccountChangeStatus.Done)
                    {
                        status = ReplacePassword(unitOfWork, account, newPassword, verificationCode);
                    }
                }
            }

            return ToResult(status);
        }

        public AccountChangeResult ConfirmEmailChange(string accessToken, string newEmail, string verificationCode)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            AccountChangeStatus status = AccountChangeStatus.RequiredField;
            if (TypedFieldValidator.AreTyped(newEmail, verificationCode))
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    status = ChangeEmail(unitOfWork, playerAccountId, PlayerAccount.NormalizeEmail(newEmail), verificationCode);
                }
            }

            return ToResult(status);
        }

        private AccountChangeStatus ReplacePassword(IUnitOfWork unitOfWork, PlayerAccount account, string newPassword, string typedCode)
        {
            VerificationCode storedCode = unitOfWork.VerificationCodes.FindMostRecent(
                account.PlayerAccountId,
                VerificationPurpose.PasswordChange);
            AccountChangeStatus status = RedeemCode(unitOfWork, storedCode, typedCode);
            if (status == AccountChangeStatus.Done)
            {
                _accessPolicy.ReplacePassword(account, newPassword);
            }

            unitOfWork.Commit();

            return status;
        }

        // A code proves only the address it was emailed to, so a code sent to another address counts as incorrect.
        private AccountChangeStatus ChangeEmail(IUnitOfWork unitOfWork, int playerAccountId, string normalizedEmail, string typedCode)
        {
            VerificationCode storedCode = unitOfWork.VerificationCodes.FindMostRecent(playerAccountId, VerificationPurpose.EmailChange);
            Email sentEmail = (storedCode != null) ? unitOfWork.VerificationCodes.FindEmailOf(storedCode.VerificationCodeId) : null;
            AccountChangeStatus status;
            if (storedCode == null)
            {
                status = AccountChangeStatus.CodeExpired;
            }
            else if ((sentEmail == null) || (sentEmail.DestinationAddress != normalizedEmail))
            {
                status = AccountChangeStatus.CodeIncorrect;
            }
            else if (unitOfWork.PlayerAccounts.FindByEmail(normalizedEmail) != null)
            {
                status = AccountChangeStatus.EmailAlreadyRegistered;
            }
            else
            {
                status = RedeemCode(unitOfWork, storedCode, typedCode);
                if (status == AccountChangeStatus.Done)
                {
                    unitOfWork.PlayerAccounts.FindByPlayerAccountId(playerAccountId).ChangeEmail(normalizedEmail);
                }

                unitOfWork.Commit();
            }

            return status;
        }

        private AccountChangeStatus RedeemCode(IUnitOfWork unitOfWork, VerificationCode storedCode, string typedCode)
        {
            CheckVerificationCodeResult checkVerificationCodeResult = CheckVerificationCodeResult.Expired;
            if (storedCode != null)
            {
                checkVerificationCodeResult = _codeRedeemer.Redeem(unitOfWork.VerificationCodes, storedCode, typedCode);
            }

            return MapCheckResult(checkVerificationCodeResult);
        }

        private static AccountChangeResult ToResult(AccountChangeStatus status)
        {
            return (status == AccountChangeStatus.Done) ? AccountChangeResult.ForDone() : AccountChangeResult.ForRejected(status);
        }

        private static AccountChangeStatus MapCheckResult(CheckVerificationCodeResult checkVerificationCodeResult)
        {
            AccountChangeStatus status;
            switch (checkVerificationCodeResult)
            {
                case CheckVerificationCodeResult.Valid:
                    status = AccountChangeStatus.Done;
                    break;
                case CheckVerificationCodeResult.InvalidFormat:
                    status = AccountChangeStatus.CodeInvalidFormat;
                    break;
                case CheckVerificationCodeResult.AlreadyUsed:
                    status = AccountChangeStatus.CodeAlreadyUsed;
                    break;
                case CheckVerificationCodeResult.Expired:
                    status = AccountChangeStatus.CodeExpired;
                    break;
                case CheckVerificationCodeResult.TooManyAttempts:
                    status = AccountChangeStatus.CodeTooManyAttempts;
                    break;
                default:
                    status = AccountChangeStatus.CodeIncorrect;
                    break;
            }

            return status;
        }
    }
}
