using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface ITwoFactorLogInPort
    {
        LogInSummary VerifyTwoFactorLogIn(string email, string verificationCode);
    }
}
