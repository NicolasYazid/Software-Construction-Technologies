using GinRummy.Domain.Entities.AccountProtection;
using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.AccountProtection
{
    public interface IAccountSettingsPort
    {
        PlayerAccount GetAccountSettings(string accessToken);

        AccountChangeResult RequestTwoFactorActivation(string accessToken);

        AccountChangeResult DisableTwoFactor(string accessToken, string password);

        AccountChangeResult RequestPasswordChange(string accessToken, string currentPassword, string newPassword);

        AccountChangeResult RequestEmailChange(string accessToken, string newEmail);

        void ChangeChatFilter(string accessToken, bool isChatFilterEnabled);
    }
}
