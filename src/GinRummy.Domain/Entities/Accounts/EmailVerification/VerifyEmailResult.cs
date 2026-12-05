namespace GinRummy.Domain.Entities.Accounts.EmailVerification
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
