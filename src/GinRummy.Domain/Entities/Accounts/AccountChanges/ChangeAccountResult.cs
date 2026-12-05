namespace GinRummy.Domain.Entities.Accounts.AccountChanges
{
    public enum ChangeAccountResult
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
