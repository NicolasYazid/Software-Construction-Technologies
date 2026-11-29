namespace GinRummy.Domain.Entities.Authentication
{
    public enum VerifyEmailResult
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
