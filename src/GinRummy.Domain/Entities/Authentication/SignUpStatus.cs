namespace GinRummy.Domain.Entities.Authentication
{
    public enum SignUpStatus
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
