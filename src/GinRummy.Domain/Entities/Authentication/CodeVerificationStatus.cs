namespace GinRummy.Domain.Entities.Authentication
{
    public enum CodeVerificationStatus
    {
        Verified,

        RequiredField,

        DisallowedCharacters,

        EmailAlreadyVerified,

        CodeInvalidFormat,

        CodeIncorrect,

        CodeExpired,

        CodeAlreadyUsed,

        CodeTooManyAttempts
    }
}
