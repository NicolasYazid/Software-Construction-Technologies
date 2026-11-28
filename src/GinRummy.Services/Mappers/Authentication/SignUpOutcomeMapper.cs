using System;

using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Domain.Entities.Authentication;

using ContractCodeRequestStatus = GinRummy.Contracts.DataContracts.Authentication.CodeRequestStatus;
using ContractCodeVerificationStatus = GinRummy.Contracts.DataContracts.Authentication.CodeVerificationStatus;
using ContractSignUpStatus = GinRummy.Contracts.DataContracts.Authentication.SignUpStatus;
using DomainCodeVerificationStatus = GinRummy.Domain.Entities.Authentication.CodeVerificationStatus;

namespace GinRummy.Services.Mappers.Authentication
{
    // The statuses of the contract carry the same names as the ones of the domain, so each one is matched by its name.
    public static class SignUpOutcomeMapper
    {
        public static SignUpOutcome MapToSignUpOutcome(SignUpResult result)
        {
            SignUpOutcome outcome = new SignUpOutcome
            {
                Status = (ContractSignUpStatus)Enum.Parse(typeof(ContractSignUpStatus), result.Status.ToString()),
                Email = (result.Account != null) ? result.Account.Email : string.Empty,
                IsVerificationCodeSent = result.IsVerificationCodeSent
            };

            return outcome;
        }

        public static ContractCodeVerificationStatus MapToCodeVerificationStatus(DomainCodeVerificationStatus status)
        {
            return (ContractCodeVerificationStatus)Enum.Parse(typeof(ContractCodeVerificationStatus), status.ToString());
        }

        public static CodeRequestOutcome MapToCodeRequestOutcome(CodeRequestResult result)
        {
            CodeRequestOutcome outcome = new CodeRequestOutcome
            {
                Status = (ContractCodeRequestStatus)Enum.Parse(typeof(ContractCodeRequestStatus), result.Status.ToString()),
                RetryAfterSeconds = (int)Math.Ceiling(result.RetryAfter.TotalSeconds)
            };

            return outcome;
        }
    }
}
