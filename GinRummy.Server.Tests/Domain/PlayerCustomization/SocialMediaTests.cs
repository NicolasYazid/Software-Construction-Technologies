using GinRummy.Domain.Entities.PlayerCustomization;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerCustomization
{
    [TestFixture]
    public class SocialMediaTests
    {
        private const string XPlatformName = "X";
        private const string FacebookPlatformName = "Facebook";
        private const string InstagramPlatformName = "Instagram";
        private const string TikTokPlatformName = "TikTok";
        private const string XAddress = "https://x.com/alice_reyes";

        [Test]
        public void Test_IsPlatformAddress_XAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, XAddress);

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_XWebAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, "https://www.x.com/alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_FacebookAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(FacebookPlatformName, "https://facebook.com/alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_FacebookWebAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(FacebookPlatformName, "https://www.facebook.com/alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_InstagramAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(InstagramPlatformName, "https://instagram.com/alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_InstagramWebAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(InstagramPlatformName, "https://www.instagram.com/alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_TikTokAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(TikTokPlatformName, "https://tiktok.com/@alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_TikTokWebAddress_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(TikTokPlatformName, "https://www.tiktok.com/@alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_PlatformNameInLowercase_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress("x", XAddress);

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_AddressInUppercase_ReturnsTrue()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, "HTTPS://X.COM/alice_reyes");

            Assert.IsTrue(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_InsecureAddress_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, "http://x.com/alice_reyes");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_AddressWithoutScheme_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, "x.com/alice_reyes");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_AddressWithoutSlashAfterDomain_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, "https://x.com");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_DomainFollowedByAnotherDomain_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, "https://x.com.example.com/alice_reyes");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_PlatformAddressInsideAnotherAddress_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, "https://example.com/https://x.com/alice_reyes");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_UnsupportedSubdomain_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(FacebookPlatformName, "https://m.facebook.com/alice_reyes");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_AddressOfAnotherPlatform_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(InstagramPlatformName, XAddress);

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_UnsupportedPlatform_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress("YouTube", "https://youtube.com/alice_reyes");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_MisspelledPlatformName_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress("Facebok", "https://facebook.com/alice_reyes");

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_NullPlatformName_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(null, XAddress);

            Assert.IsFalse(isPlatformAddress);
        }

        [Test]
        public void Test_IsPlatformAddress_NullAddress_ReturnsFalse()
        {
            bool isPlatformAddress = SocialMedia.IsPlatformAddress(XPlatformName, null);

            Assert.IsFalse(isPlatformAddress);
        }
    }
}
