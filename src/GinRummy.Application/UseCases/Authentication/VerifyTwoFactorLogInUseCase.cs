using System;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.AccountProtection;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Ports.AccountProtection;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Authentication
{
    public class VerifyTwoFactorLogInUseCase : ITwoFactorLogInPort
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly VerificationCodeRedeemer _codeRedeemer;

        public VerifyTwoFactorLogInUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountAccessPolicy accessPolicy,
            VerificationCodeRedeemer codeRedeemer)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _codeRedeemer = codeRedeemer ?? throw new ArgumentNullException(nameof(codeRedeemer));
        }

        public LogInSummary VerifyTwoFactorLogIn(string email, string verificationCode)
        {
            LogInSummary logInSummary;
            if (!TypedFieldValidator.AreTyped(email, verificationCode))
            {
                logInSummary = LogInSummary.ForRejected(LogInResult.RequiredField);
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(email))
            {
                logInSummary = LogInSummary.ForRejected(LogInResult.DisallowedCharacters);
            }
            else
            {
                logInSummary = RedeemCode(email, verificationCode);
            }

            return logInSummary;
        }

        private LogInSummary RedeemCode(string email, string verificationCode)
        {
            LogInSummary logInSummary;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccounts.FindByEmail(PlayerAccount.NormalizeEmail(email));
                VerificationCode storedCode = FindStoredCode(unitOfWork.VerificationCodes, account);
                CheckVerificationCodeResult checkVerificationCodeResult = CheckVerificationCodeResult.Expired;
                if (storedCode != null)
                {
                    checkVerificationCodeResult = _codeRedeemer.Redeem(unitOfWork.VerificationCodes, storedCode, verificationCode);
                }

                if (checkVerificationCodeResult != CheckVerificationCodeResult.Valid)
                {
                    unitOfWork.Commit();
                    logInSummary = LogInSummary.ForRejected(MapRejectedCode(checkVerificationCodeResult));
                }
                else
                {
                    logInSummary = _accessPolicy.FindAccessRejection(account, unitOfWork.Moderation.GetBansOf(account.PlayerAccountId))
                        ?? GrantAccess(unitOfWork, account);
                }
            }

            return logInSummary;
        }

        private LogInSummary GrantAccess(IUnitOfWork unitOfWork, PlayerAccount account)
        {
            AccessToken accessToken = _accessPolicy.GrantAccess(account);
            unitOfWork.Commit();

            return LogInSummary.ForSignedIn(account, accessToken);
        }

        private static VerificationCode FindStoredCode(IVerificationCodeRepository codes, PlayerAccount account)
        {
            VerificationCode storedCode = null;
            if (account != null)
            {
                storedCode = codes.FindMostRecent(account.PlayerAccountId, VerificationPurpose.TwoFactorLogin);
            }

            return storedCode;
        }

        private static LogInResult MapRejectedCode(CheckVerificationCodeResult checkVerificationCodeResult)
        {
            LogInResult logInResult;
            switch (checkVerificationCodeResult)
            {
                case CheckVerificationCodeResult.InvalidFormat:
                    logInResult = LogInResult.CodeInvalidFormat;
                    break;
                case CheckVerificationCodeResult.AlreadyUsed:
                    logInResult = LogInResult.CodeAlreadyUsed;
                    break;
                case CheckVerificationCodeResult.Expired:
                    logInResult = LogInResult.CodeExpired;
                    break;
                case CheckVerificationCodeResult.TooManyAttempts:
                    logInResult = LogInResult.CodeTooManyAttempts;
                    break;
                default:
                    logInResult = LogInResult.CodeIncorrect;
                    break;
            }

            return logInResult;
        }
    }
}
