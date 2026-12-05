namespace GinRummy.Contracts.DataContracts.Authentication
{
    public enum CodeRequestStatus
    {
        Sent,
        RequiredField,
        DisallowedCharacters,
        EmailAlreadyVerified,
        ResendLimitReached
    }
}
