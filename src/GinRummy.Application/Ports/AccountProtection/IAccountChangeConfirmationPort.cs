using GinRummy.Domain.Entities.AccountProtection;

namespace GinRummy.Application.Ports.AccountProtection
{
    public interface IAccountChangeConfirmationPort
    {
        ChangeAccountSummary ConfirmTwoFactorActivation(string accessToken, string verificationCode);

        ChangeAccountSummary ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode);

        ChangeAccountSummary ConfirmEmailChange(string accessToken, string newEmail, string verificationCode);
    }
}
