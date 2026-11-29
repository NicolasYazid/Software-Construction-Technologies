namespace GinRummy.Domain.Entities.AccountProtection
{
    public enum CheckVerificationCodeResult
    {
        Valid,

        InvalidFormat,

        AlreadyUsed,

        Expired,

        TooManyAttempts,

        Incorrect
    }
}
