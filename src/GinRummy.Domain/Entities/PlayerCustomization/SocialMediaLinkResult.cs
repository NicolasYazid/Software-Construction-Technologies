namespace GinRummy.Domain.Entities.PlayerCustomization
{
    public class SocialMediaLinkResult
    {
        public SocialMediaLinkResult(ProfileEditStatus status, SocialMedia link)
        {
            Status = status;
            Link = link;
        }

        public ProfileEditStatus Status { get; private set; }

        public SocialMedia Link { get; private set; }
    }
}
