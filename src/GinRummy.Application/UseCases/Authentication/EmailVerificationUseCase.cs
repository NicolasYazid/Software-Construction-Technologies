using System;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.AccountProtection;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Ports.AccountProtection;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Authentication
{
    public class EmailVerificationUseCase : IEmailVerificationPort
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

        public CodeVerificationStatus VerifyEmail(string email, string verificationCode)
        {
            CodeVerificationStatus status;
            if (!TypedFieldValidator.AreTyped(email, verificationCode))
            {
                status = CodeVerificationStatus.RequiredField;
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(email))
            {
                status = CodeVerificationStatus.DisallowedCharacters;
            }
            else
            {
                status = RedeemCode(email, verificationCode);
            }

            return status;
        }

        public CodeRequestResult ResendVerificationCode(string email)
        {
            CodeRequestResult result;
            if (!TypedFieldValidator.AreTyped(email))
            {
                result = CodeRequestResult.ForRejected(CodeRequestStatus.RequiredField);
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(email))
            {
                result = CodeRequestResult.ForRejected(CodeRequestStatus.DisallowedCharacters);
            }
            else
            {
                result = RequestNewCode(email);
            }

            return result;
        }

        // The attempts of a rejected code are saved too, so the work is committed whatever the code turned out to be.
        private CodeVerificationStatus RedeemCode(string email, string verificationCode)
        {
            CodeVerificationStatus status = CodeVerificationStatus.EmailAlreadyVerified;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccounts.FindByEmail(PlayerAccount.NormalizeEmail(email));
                if ((account == null) || !account.IsEmailVerified)
                {
                    VerificationCode storedCode = FindStoredCode(unitOfWork.VerificationCodes, account);
                    VerificationCodeCheckResult checkResult = VerificationCodeCheckResult.Expired;
                    if (storedCode != null)
                    {
                        checkResult = _codeRedeemer.Redeem(unitOfWork.VerificationCodes, storedCode, verificationCode);
                    }

                    if (checkResult == VerificationCodeCheckResult.Valid)
                    {
                        account.MarkEmailVerified();
                    }

                    unitOfWork.Commit();
                    status = MapCheckResult(checkResult);
                }
            }

            return status;
        }

        // An email without an account answers as sent, so the screen does not reveal which emails are registered.
        private CodeRequestResult RequestNewCode(string email)
        {
            CodeRequestResult result = CodeRequestResult.ForSent();
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount account = unitOfWork.PlayerAccounts.FindByEmail(PlayerAccount.NormalizeEmail(email));
                if ((account != null) && account.IsEmailVerified)
                {
                    result = CodeRequestResult.ForRejected(CodeRequestStatus.EmailAlreadyVerified);
                }
                else if (account != null)
                {
                    result = SendNewCode(unitOfWork, account);
                }
            }

            return result;
        }

        private CodeRequestResult SendNewCode(IUnitOfWork unitOfWork, PlayerAccount account)
        {
            CodeRequestResult result = CodeRequestResult.ForSent();
            TimeSpan wait = _codeSender.FindSendWait(unitOfWork, account, VerificationPurpose.CreateAccount);
            if (wait > TimeSpan.Zero)
            {
                result = CodeRequestResult.ForLimitReached(wait);
            }
            else
            {
                EmailDeliveryStatus deliveryStatus = _codeSender.Send(unitOfWork, account, VerificationPurpose.CreateAccount);
                unitOfWork.Commit();
                if (deliveryStatus == EmailDeliveryStatus.Failed)
                {
                    throw new VerificationEmailNotSentException("The code that verifies the email could not be emailed.");
                }
            }

            return result;
        }

        private static VerificationCode FindStoredCode(IVerificationCodeRepository codes, PlayerAccount account)
        {
            VerificationCode storedCode = null;
            if (account != null)
            {
                storedCode = codes.FindMostRecent(account.PlayerAccountId, VerificationPurpose.CreateAccount);
            }

            return storedCode;
        }

        private static CodeVerificationStatus MapCheckResult(VerificationCodeCheckResult checkResult)
        {
            CodeVerificationStatus status;
            switch (checkResult)
            {
                case VerificationCodeCheckResult.Valid:
                    status = CodeVerificationStatus.Verified;
                    break;
                case VerificationCodeCheckResult.InvalidFormat:
                    status = CodeVerificationStatus.CodeInvalidFormat;
                    break;
                case VerificationCodeCheckResult.AlreadyUsed:
                    status = CodeVerificationStatus.CodeAlreadyUsed;
                    break;
                case VerificationCodeCheckResult.Expired:
                    status = CodeVerificationStatus.CodeExpired;
                    break;
                case VerificationCodeCheckResult.TooManyAttempts:
                    status = CodeVerificationStatus.CodeTooManyAttempts;
                    break;
                default:
                    status = CodeVerificationStatus.CodeIncorrect;
                    break;
            }

            return status;
        }
    }
}
