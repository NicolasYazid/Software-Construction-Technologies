namespace GinRummy.Domain.Entities.Accounts.VerificationCodes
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
