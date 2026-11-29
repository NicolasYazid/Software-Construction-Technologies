namespace GinRummy.Domain.Entities.Authentication
{
    public enum LogInResult
    {
        Accepted,

        RequiredField,

        DisallowedCharacters,

        InvalidCredentials,

        EmailNotVerified,

        AccountBanned,

        ResendLimitReached,

        CodeInvalidFormat,

        CodeIncorrect,

        CodeExpired,

        CodeAlreadyUsed,

        CodeTooManyAttempts
    }
}
