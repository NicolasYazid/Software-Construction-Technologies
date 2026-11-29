namespace GinRummy.Domain.Entities.Authentication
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
