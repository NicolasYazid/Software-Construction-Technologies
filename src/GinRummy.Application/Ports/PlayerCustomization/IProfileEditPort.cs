using GinRummy.Domain.Entities.PlayerCustomization;

namespace GinRummy.Application.Ports.PlayerCustomization
{
    public interface IProfileEditPort
    {
        ProfileEditStatus SaveProfileChanges(string accessToken, string username, string bio);

        byte[] GetProfilePicture(string accessToken, int publicTag);

        ProfileEditStatus ChangeProfilePicture(string accessToken, byte[] picture);

        void RemoveProfilePicture(string accessToken);

        SocialMediaLinkResult LinkSocialMedia(string accessToken, string platformName, string url);

        void UnlinkSocialMedia(string accessToken, int socialMediaId);

        ProfileEditStatus ChangeLanguage(string accessToken, string localeCode);
    }
}
