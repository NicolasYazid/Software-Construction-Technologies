using GinRummy.Domain.Entities.Accounts.AccountChanges;

namespace GinRummy.Application.Ports.AccountProtection
{
    public interface IConfirmAccountChangeUseCase
    {
        ChangeAccountSummary ConfirmTwoFactorActivation(string accessToken, string verificationCode);

        ChangeAccountSummary ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode);

        ChangeAccountSummary ConfirmEmailChange(string accessToken, string newEmail, string verificationCode);
    }
}
