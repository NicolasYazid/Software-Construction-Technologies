using System;

using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Domain.Entities.Accounts.EmailVerification;
using GinRummy.Domain.Entities.Accounts.SignUp;
using ContractCodeRequestStatus = GinRummy.Contracts.DataContracts.Authentication.CodeRequestStatus;
using ContractCodeVerificationStatus = GinRummy.Contracts.DataContracts.Authentication.CodeVerificationStatus;
using ContractSignUpStatus = GinRummy.Contracts.DataContracts.Authentication.SignUpStatus;

namespace GinRummy.Services.Mappers.Authentication
{
    // The statuses of the contract carry the same names as the ones of the domain, so each one is matched by its name.
    public static class SignUpOutcomeMapper
    {
        public static SignUpOutcome MapToSignUpOutcome(SignUpSummary signUpSummary)
        {
            SignUpOutcome outcome = new SignUpOutcome
            {
                Status = (ContractSignUpStatus)Enum.Parse(typeof(ContractSignUpStatus), signUpSummary.SignUpResult.ToString()),
                Email = (signUpSummary.Account != null) ? signUpSummary.Account.Email : string.Empty,
                IsVerificationCodeSent = signUpSummary.IsVerificationCodeSent
            };

            return outcome;
        }

        public static ContractCodeVerificationStatus MapToCodeVerificationStatus(VerifyEmailResult verifyEmailResult)
        {
            return (ContractCodeVerificationStatus)Enum.Parse(typeof(ContractCodeVerificationStatus), verifyEmailResult.ToString());
        }

        public static CodeRequestOutcome MapToCodeRequestOutcome(ResendVerificationCodeSummary resendVerificationCodeSummary)
        {
            CodeRequestOutcome outcome = new CodeRequestOutcome
            {
                Status = (ContractCodeRequestStatus)Enum.Parse(
                    typeof(ContractCodeRequestStatus),
                    resendVerificationCodeSummary.ResendVerificationCodeResult.ToString()),
                RetryAfterSeconds = (int)Math.Ceiling(resendVerificationCodeSummary.RetryAfter.TotalSeconds)
            };

            return outcome;
        }
    }
}
