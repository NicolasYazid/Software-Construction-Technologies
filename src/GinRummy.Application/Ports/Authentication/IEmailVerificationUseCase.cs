using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface IEmailVerificationUseCase
    {
        VerifyEmailResult VerifyEmail(string email, string verificationCode);

        ResendVerificationCodeSummary ResendVerificationCode(string email);
    }
}
