using GinRummy.Domain.Entities.Accounts.AccountChanges;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;

namespace GinRummy.Application.Ports.AccountProtection
{
    public interface IAccountSettingsUseCase
    {
        PlayerAccount GetAccountSettings(string accessToken);

        ChangeAccountSummary RequestTwoFactorActivation(string accessToken);

        ChangeAccountSummary DisableTwoFactor(string accessToken, string password);

        ChangeAccountSummary RequestPasswordChange(string accessToken, string currentPassword, string newPassword);

        ChangeAccountSummary RequestEmailChange(string accessToken, string newEmail);

        void ChangeChatFilter(string accessToken, bool isChatFilterEnabled);
    }
}
