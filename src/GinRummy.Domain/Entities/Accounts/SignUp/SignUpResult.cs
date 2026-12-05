namespace GinRummy.Domain.Entities.Accounts.SignUp
{
    public enum SignUpResult
    {
        Created,

        RequiredField,

        DisallowedCharacters,

        InvalidEmailFormat,

        FieldTooLong,

        WeakPassword,

        EmailAlreadyRegistered
    }
}
