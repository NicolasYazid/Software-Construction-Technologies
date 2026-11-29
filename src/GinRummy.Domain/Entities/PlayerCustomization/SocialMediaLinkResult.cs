namespace GinRummy.Domain.Entities.PlayerCustomization
{
    public class SocialMediaLinkResult
    {
        public SocialMediaLinkResult(EditProfileResult editProfileResult, SocialMedia link)
        {
            EditProfileResult = editProfileResult;
            Link = link;
        }

        public EditProfileResult EditProfileResult { get; private set; }

        public SocialMedia Link { get; private set; }
    }
}
