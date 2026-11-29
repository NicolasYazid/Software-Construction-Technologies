namespace GinRummy.Domain.Entities.PlayerCustomization
{
    public class LinkSocialMediaSummary
    {
        public LinkSocialMediaSummary(EditProfileResult editProfileResult, SocialMedia link)
        {
            EditProfileResult = editProfileResult;
            Link = link;
        }

        public EditProfileResult EditProfileResult { get; private set; }

        public SocialMedia Link { get; private set; }
    }
}
