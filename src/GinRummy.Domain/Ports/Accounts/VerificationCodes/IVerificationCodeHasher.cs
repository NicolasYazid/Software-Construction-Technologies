namespace GinRummy.Domain.Ports.Accounts.VerificationCodes
{
    public interface IVerificationCodeHasher
    {
        string ComputeHash(string code);

        bool VerifyCode(string code, string hash);
    }
}
