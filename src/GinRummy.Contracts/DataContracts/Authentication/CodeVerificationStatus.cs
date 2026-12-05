namespace GinRummy.Contracts.DataContracts.Authentication
{
    public enum CodeVerificationStatus
    {
        Verified,
        RequiredField,
        DisallowedCharacters,
        EmailAlreadyVerified,
        CodeInvalidFormat,
        CodeIncorrect,
        CodeExpired,
        CodeAlreadyUsed,
        CodeTooManyAttempts
    }
}
