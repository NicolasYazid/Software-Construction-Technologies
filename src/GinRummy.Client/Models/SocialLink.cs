using System;

namespace GinRummy.Client.Models
{
    public sealed class SocialLink
    {
        public const int UrlMaxLength = 255;

        public SocialLink(int socialMediaId, string platformName, string url)
        {
            SocialMediaId = socialMediaId;
            PlatformName = platformName ?? throw new ArgumentNullException(nameof(platformName));
            Url = url ?? throw new ArgumentNullException(nameof(url));
        }

        public int SocialMediaId { get; private set; }
        public string PlatformName { get; private set; }
        public string Url { get; private set; }
    }
}
