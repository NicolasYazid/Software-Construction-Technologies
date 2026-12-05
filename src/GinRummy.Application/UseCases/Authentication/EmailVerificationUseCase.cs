using System;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.EmailVerification;
using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Ports.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Authentication
{
    public class EmailVerificationUseCase : IEmailVerificationUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly VerificationCodeRedeemer _codeRedeemer;
        private readonly VerificationCodeSender _codeSender;

        public EmailVerificationUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            VerificationCodeRedeemer codeRedeemer,
            VerificationCodeSender codeSender)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _codeRedeemer = codeRedeemer ?? throw new ArgumentNullException(nameof(codeRedeemer));
            _codeSender = codeSender ?? throw new ArgumentNullException(nameof(codeSender));
        }

        public VerifyEmailResult VerifyEmail(string email, string verificationCode)
        {
            VerifyEmailResult verifyEmailResult;
            if (!TypedFieldValidator.AreTyped(email, verificationCode))
            {
                verifyEmailResult = VerifyEmailResult.RequiredField;
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(email))
            {
                verifyEmailResult = VerifyEmailResult.DisallowedCharacters;
            }
            else
            {
                verifyEmailResult = RedeemCode(email, verificationCode);
            }

            return verifyEmailResult;
        }

        public ResendVerificationCodeSummary ResendVerificationCode(string email)
        {
            ResendVerificationCodeSummary resendVerificationCodeSummary;
            if (!TypedFieldValidator.AreTyped(email))
            {
                resendVerificationCodeSummary = ResendVerificationCodeSummary.ForRejected(ResendVerificationCodeResult.RequiredField);
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(email))
            {
                resendVerificationCodeSummary = ResendVerificationCodeSummary.ForRejected(
                    ResendVerificationCodeResult.DisallowedCharacters);
            }
            else
            {
                resendVerificationCodeSummary = RequestNewCode(email);
            }

            return resendVerificationCodeSummary;
        }

        // The attempts of a rejected code are saved too, so the work is committed whatever the code turned out to be.
        private VerifyEmailResult RedeemCode(string email, string verificationCode)
        {
            VerifyEmailResult verifyEmailResult = VerifyEmailResult.EmailAlreadyVerified;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByEmail(PlayerAccount.NormalizeEmail(email));
                if ((account == null) || !account.IsEmailVerified)
                {
                    VerificationCode storedCode = FindStoredCode(unitOfWork.VerificationCodeRepository, account);
                    CheckVerificationCodeResult checkVerificationCodeResult = CheckVerificationCodeResult.Expired;
                    if (storedCode != null)
                    {
                        checkVerificationCodeResult = _codeRedeemer.Redeem(unitOfWork.VerificationCodeRepository, storedCode,
                            verificationCode);
                    }

                    if (checkVerificationCodeResult == CheckVerificationCodeResult.Valid)
                    {
                        account.MarkEmailVerified();
                    }

                    unitOfWork.Commit();
                    verifyEmailResult = MapCheckResult(checkVerificationCodeResult);
                }
            }

            return verifyEmailResult;
        }

        // An email without an account answers as sent, so the screen does not reveal which emails are registered.
        private ResendVerificationCodeSummary RequestNewCode(string email)
        {
            ResendVerificationCodeSummary resendVerificationCodeSummary = ResendVerificationCodeSummary.ForSent();
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccountRepository.FindByEmail(PlayerAccount.NormalizeEmail(email));
                if ((account != null) && account.IsEmailVerified)
                {
                    resendVerificationCodeSummary = ResendVerificationCodeSummary.ForRejected(
                        ResendVerificationCodeResult.EmailAlreadyVerified);
                }
                else if (account != null)
                {
                    resendVerificationCodeSummary = SendNewCode(unitOfWork, account);
                }
            }

            return resendVerificationCodeSummary;
        }

        private ResendVerificationCodeSummary SendNewCode(IUnitOfWork unitOfWork, PlayerAccount account)
        {
            ResendVerificationCodeSummary resendVerificationCodeSummary = ResendVerificationCodeSummary.ForSent();
            TimeSpan wait = _codeSender.FindSendWait(unitOfWork, account, VerificationPurpose.CreateAccount);
            if (wait > TimeSpan.Zero)
            {
                resendVerificationCodeSummary = ResendVerificationCodeSummary.ForLimitReached(wait);
            }
            else
            {
                SendEmailResult sendEmailResult = _codeSender.Send(unitOfWork, account, VerificationPurpose.CreateAccount);
                unitOfWork.Commit();
                if (sendEmailResult == SendEmailResult.Failed)
                {
                    throw new VerificationEmailNotSentException("The code that verifies the email could not be emailed.");
                }
            }

            return resendVerificationCodeSummary;
        }

        private static VerificationCode FindStoredCode(IVerificationCodeRepository verificationCodeRepository, PlayerAccount account)
        {
            VerificationCode storedCode = null;
            if (account != null)
            {
                storedCode = verificationCodeRepository.FindMostRecent(account.PlayerAccountId, VerificationPurpose.CreateAccount);
            }

            return storedCode;
        }

        private static VerifyEmailResult MapCheckResult(CheckVerificationCodeResult checkVerificationCodeResult)
        {
            VerifyEmailResult verifyEmailResult;
            switch (checkVerificationCodeResult)
            {
                case CheckVerificationCodeResult.Valid:
                    verifyEmailResult = VerifyEmailResult.Verified;
                    break;
                case CheckVerificationCodeResult.InvalidFormat:
                    verifyEmailResult = VerifyEmailResult.CodeInvalidFormat;
                    break;
                case CheckVerificationCodeResult.AlreadyUsed:
                    verifyEmailResult = VerifyEmailResult.CodeAlreadyUsed;
                    break;
                case CheckVerificationCodeResult.Expired:
                    verifyEmailResult = VerifyEmailResult.CodeExpired;
                    break;
                case CheckVerificationCodeResult.TooManyAttempts:
                    verifyEmailResult = VerifyEmailResult.CodeTooManyAttempts;
                    break;
                default:
                    verifyEmailResult = VerifyEmailResult.CodeIncorrect;
                    break;
            }

            return verifyEmailResult;
        }
    }
}
