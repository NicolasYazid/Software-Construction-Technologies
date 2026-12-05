namespace GinRummy.Domain.Entities.Accounts.EmailVerification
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
