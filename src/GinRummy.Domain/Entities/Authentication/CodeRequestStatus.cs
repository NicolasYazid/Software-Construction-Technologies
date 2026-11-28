namespace GinRummy.Domain.Entities.Authentication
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
