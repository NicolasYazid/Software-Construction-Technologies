using GinRummy.Domain.Entities.Accounts.LogIn;

namespace GinRummy.Application.Ports.Authentication
{
    public interface IVerifyTwoFactorLogInUseCase
    {
        LogInSummary VerifyTwoFactorLogIn(string email, string verificationCode);
    }
}
