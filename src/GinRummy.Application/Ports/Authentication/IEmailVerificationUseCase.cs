using GinRummy.Domain.Entities.Accounts.EmailVerification;

namespace GinRummy.Application.Ports.Authentication
{
    public interface IEmailVerificationUseCase
    {
        VerifyEmailResult VerifyEmail(string email, string verificationCode);

        ResendVerificationCodeSummary ResendVerificationCode(string email);
    }
}
