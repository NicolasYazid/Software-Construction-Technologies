namespace GinRummy.Domain.Ports.Accounts.VerificationCodes
{
    public interface IVerificationCodeGenerator
    {
        string GenerateCode();
    }
}
