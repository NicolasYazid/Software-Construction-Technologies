using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface IEmailVerificationPort
    {
        CodeVerificationStatus VerifyEmail(string email, string verificationCode);

        CodeRequestResult ResendVerificationCode(string email);
    }
}
