namespace GinRummy.Domain.Entities.Authentication
{
    public enum ResendVerificationCodeResult
    {
        Sent,

        RequiredField,

        DisallowedCharacters,

        EmailAlreadyVerified,

        ResendLimitReached
    }
}
