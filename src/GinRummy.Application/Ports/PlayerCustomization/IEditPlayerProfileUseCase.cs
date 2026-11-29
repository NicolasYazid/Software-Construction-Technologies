using GinRummy.Domain.Entities.PlayerCustomization;

namespace GinRummy.Application.Ports.PlayerCustomization
{
    public interface IEditPlayerProfileUseCase
    {
        EditProfileResult SaveProfileChanges(string accessToken, string username, string bio);

        byte[] GetProfilePicture(string accessToken, int publicTag);

        EditProfileResult ChangeProfilePicture(string accessToken, byte[] picture);

        void RemoveProfilePicture(string accessToken);

        LinkSocialMediaSummary LinkSocialMedia(string accessToken, string platformName, string url);

        void UnlinkSocialMedia(string accessToken, int socialMediaId);

        EditProfileResult ChangeLanguage(string accessToken, string localeCode);
    }
}
