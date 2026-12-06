using System;
using System.Collections.Generic;
using System.Linq;

namespace GinRummy.Domain.Entities.PlayerCustomization
{
    public class SocialMedia
    {
        public const int UrlMaxLength = 255;

        public const int PlatformNameMaxLength = 100;

        private const string XAddressStart = "https://x.com/";
        private const string XWebAddressStart = "https://www.x.com/";
        private const string FacebookAddressStart = "https://facebook.com/";
        private const string FacebookWebAddressStart = "https://www.facebook.com/";
        private const string InstagramAddressStart = "https://instagram.com/";
        private const string InstagramWebAddressStart = "https://www.instagram.com/";
        private const string TikTokAddressStart = "https://tiktok.com/";
        private const string TikTokWebAddressStart = "https://www.tiktok.com/";

        private static readonly Dictionary<string, string[]> s_addressStartsByPlatformName =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "X", new[] { XAddressStart, XWebAddressStart } },
                { "Facebook", new[] { FacebookAddressStart, FacebookWebAddressStart } },
                { "Instagram", new[] { InstagramAddressStart, InstagramWebAddressStart } },
                { "TikTok", new[] { TikTokAddressStart, TikTokWebAddressStart } }
            };

        public SocialMedia(int playerAccountId, string platformName, string url)
        {
            ValidatePlayerAccountId(playerAccountId);
            ValidateText(platformName, PlatformNameMaxLength, nameof(platformName));
            ValidateText(url, UrlMaxLength, nameof(url));

            PlayerAccountId = playerAccountId;
            PlatformName = platformName.Trim();
            Url = url.Trim();
        }

        protected SocialMedia()
        {
        }

        public int SocialMediaId { get; private set; }

        public int PlayerAccountId { get; private set; }

        public string PlatformName { get; private set; }

        public string Url { get; private set; }

        public static bool IsPlatformAddress(string platformName, string url)
        {
            string address = url ?? string.Empty;
            string[] addressStarts;
            bool isSupportedPlatform = s_addressStartsByPlatformName.TryGetValue(platformName ?? string.Empty, out addressStarts);
            bool isPlatformAddress = isSupportedPlatform
                && addressStarts.Any(addressStart => address.StartsWith(addressStart, StringComparison.OrdinalIgnoreCase))
                ? true
                : false;

            return isPlatformAddress;
        }

        private static void ValidatePlayerAccountId(int playerAccountId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account that owns the social media link must be positive.");
            }
        }

        private static void ValidateText(string text, int maxLength, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Text is required.", parameterName);
            }

            if (text.Trim().Length > maxLength)
            {
                throw new ArgumentException("Text is too long.", parameterName);
            }
        }
    }
}
