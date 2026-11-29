using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface IVerifyTwoFactorLogInUseCase
    {
        LogInSummary VerifyTwoFactorLogIn(string email, string verificationCode);
    }
}
