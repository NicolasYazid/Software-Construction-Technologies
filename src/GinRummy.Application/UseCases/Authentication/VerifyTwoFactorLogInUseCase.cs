using System;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.Accounts.LogIn;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Ports.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Authentication
{
    public class VerifyTwoFactorLogInUseCase : IVerifyTwoFactorLogInUseCase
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
                logInSummary = LogInSummary.ForRejected(ValidateFieldsResult.RequiredField);
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(email))
            {
                logInSummary = LogInSummary.ForRejected(ValidateFieldsResult.DisallowedCharacters);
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
                PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByEmail(PlayerAccount.NormalizeEmail(email));
                VerificationCode storedCode = FindStoredCode(unitOfWork.VerificationCodeRepository, account);
                CheckVerificationCodeResult checkVerificationCodeResult = CheckVerificationCodeResult.Expired;
                if (storedCode != null)
                {
                    checkVerificationCodeResult = _codeRedeemer.Redeem(unitOfWork.VerificationCodeRepository, storedCode, verificationCode);
                }

                if (checkVerificationCodeResult != CheckVerificationCodeResult.Valid)
                {
                    unitOfWork.Commit();
                    logInSummary = LogInSummary.ForRejected(checkVerificationCodeResult);
                }
                else
                {
                    logInSummary = _accessPolicy.FindAccessRejection(account,
                            unitOfWork.ModerationRepository.FindPermanentBanOf(account.PlayerAccountId))
                        ?? GrantAccess(unitOfWork, account);
                    logInSummary.RegisterValidCode();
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

        private static VerificationCode FindStoredCode(IVerificationCodeRepository verificationCodeRepository, PlayerAccount account)
        {
            VerificationCode storedCode = null;
            if (account != null)
            {
                storedCode = verificationCodeRepository.FindMostRecent(account.PlayerAccountId, VerificationPurpose.TwoFactorLogin);
            }

            return storedCode;
        }
    }
}
