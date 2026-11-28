namespace GinRummy.Contracts.DataContracts.Authentication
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
