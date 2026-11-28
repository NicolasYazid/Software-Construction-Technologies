using GinRummy.Domain.Entities.AccountProtection;

namespace GinRummy.Application.Ports.AccountProtection
{
    public interface IAccountChangeConfirmationPort
    {
        AccountChangeResult ConfirmTwoFactorActivation(string accessToken, string verificationCode);

        AccountChangeResult ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode);

        AccountChangeResult ConfirmEmailChange(string accessToken, string newEmail, string verificationCode);
    }
}
