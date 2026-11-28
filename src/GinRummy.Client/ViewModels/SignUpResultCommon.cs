using System.Collections.Generic;

using GinRummy.Client.SignUpServiceReference;

namespace GinRummy.Client.ViewModels
{
    // The sign-up, the verification and the request for a new code answer with statuses that share their names,
    // so the sign-up screen and the verification screen choose their message here by that name.
    public static class SignUpResultCommon
    {
        private const string EmailAlreadyRegisteredKey = "Error_AuthEmailAlreadyRegistered";
        private const string InvalidEmailFormatKey = "Error_ValInvalidEmailFormat";
        private const string FieldTooLongKey = "Error_ValFieldLength";
        private const string WeakPasswordKey = "Error_ValWeakPassword";
        private const string RequiredFieldKey = "Error_ValRequiredField";
        private const string DisallowedCharactersKey = "Error_ValDisallowedCharacters";
        private const string ResendLimitReachedKey = "Error_AuthResendLimitReached";
        private const string ServiceUnavailableKey = "Error_SysServiceUnavailable";
        private const string CodeInvalidFormatKey = "Error_ValInvalidCodeFormat";
        private const string CodeIncorrectKey = "Error_AuthCodeInvalid";
        private const string CodeExpiredKey = "Error_AuthCodeExpired";
        private const string CodeAlreadyUsedKey = "Error_AuthCodeAlreadyUsed";
        private const string CodeTooManyAttemptsKey = "Error_AuthTooManyAttempts";

        private static readonly IDictionary<string, string> s_messageKeys = new Dictionary<string, string>
        {
            { nameof(SignUpStatus.RequiredField), RequiredFieldKey },
            { nameof(SignUpStatus.DisallowedCharacters), DisallowedCharactersKey },
            { nameof(SignUpStatus.EmailAlreadyRegistered), EmailAlreadyRegisteredKey },
            { nameof(SignUpStatus.InvalidEmailFormat), InvalidEmailFormatKey },
            { nameof(SignUpStatus.FieldTooLong), FieldTooLongKey },
            { nameof(SignUpStatus.WeakPassword), WeakPasswordKey },
            { nameof(CodeRequestStatus.ResendLimitReached), ResendLimitReachedKey },
            { nameof(CodeVerificationStatus.CodeInvalidFormat), CodeInvalidFormatKey },
            { nameof(CodeVerificationStatus.CodeIncorrect), CodeIncorrectKey },
            { nameof(CodeVerificationStatus.CodeExpired), CodeExpiredKey },
            { nameof(CodeVerificationStatus.CodeAlreadyUsed), CodeAlreadyUsedKey },
            { nameof(CodeVerificationStatus.CodeTooManyAttempts), CodeTooManyAttemptsKey }
        };

        public static string ResolveMessageKey(object status)
        {
            string messageKey;
            if (!s_messageKeys.TryGetValue(status.ToString(), out messageKey))
            {
                messageKey = ServiceUnavailableKey;
            }

            return messageKey;
        }
    }
}
