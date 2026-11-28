namespace GinRummy.Domain.Entities.AccountProtection
{
    public enum AccountChangeStatus
    {
        Done,

        RequiredField,

        DisallowedCharacters,

        InvalidCredentials,

        WeakPassword,

        SamePassword,

        InvalidEmailFormat,

        EmailAlreadyRegistered,

        CodeInvalidFormat,

        CodeIncorrect,

        CodeExpired,

        CodeAlreadyUsed,

        CodeTooManyAttempts,

        ResendLimitReached
    }
}
