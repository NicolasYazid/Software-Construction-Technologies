using System;

using GinRummy.Application.UseCases.PlayerModeration;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.PlayerModeration
{
    [TestFixture]
    public class BannedAccountTokenSignerTests
    {
        private const int BannedPlayerAccountId = 7;
        private const int PlayerAccountId = 8;
        private const int GuestSessionId = 9;
        private const string Token = "token";

        private static readonly DateTime s_moment = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
        private static readonly TimeSpan s_tokenLifetime = TimeSpan.FromHours(1);

        [Test]
        public void Test_Constructor_NullAccessTokenSigner_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new BannedAccountTokenSigner(null, CreateBannedPlayerAccounts()));
        }

        [Test]
        public void Test_Constructor_NullBannedPlayerAccounts_ThrowsArgumentNullException()
        {
            FakeAccessTokenSigner fakeAccessTokenSigner = new FakeAccessTokenSigner(AccessTokenOwner.OfPlayerAccount(PlayerAccountId));

            Assert.Throws<ArgumentNullException>(() => new BannedAccountTokenSigner(fakeAccessTokenSigner, null));
        }

        [Test]
        public void Test_ReadAccessTokenOwner_BannedPlayer_ThrowsInvalidAccessTokenException()
        {
            BannedAccountTokenSigner bannedAccountTokenSigner = CreateSigner(AccessTokenOwner.OfPlayerAccount(BannedPlayerAccountId));

            Assert.Throws<InvalidAccessTokenException>(() => bannedAccountTokenSigner.ReadAccessTokenOwner(Token, s_moment));
        }

        [Test]
        public void Test_ReadAccessTokenOwner_PlayerNotBanned_ReturnsTheOwner()
        {
            AccessTokenOwner accessTokenOwner = AccessTokenOwner.OfPlayerAccount(PlayerAccountId);
            BannedAccountTokenSigner bannedAccountTokenSigner = CreateSigner(accessTokenOwner);

            AccessTokenOwner readAccessTokenOwner = bannedAccountTokenSigner.ReadAccessTokenOwner(Token, s_moment);

            Assert.AreEqual(accessTokenOwner, readAccessTokenOwner);
        }

        [Test]
        public void Test_ReadAccessTokenOwner_Guest_ReturnsTheOwner()
        {
            AccessTokenOwner accessTokenOwner = AccessTokenOwner.OfGuestSession(GuestSessionId);
            BannedAccountTokenSigner bannedAccountTokenSigner = CreateSigner(accessTokenOwner);

            AccessTokenOwner readAccessTokenOwner = bannedAccountTokenSigner.ReadAccessTokenOwner(Token, s_moment);

            Assert.AreEqual(accessTokenOwner, readAccessTokenOwner);
        }

        [Test]
        public void Test_Sign_AnyOwner_ReturnsTheTokenOfTheWrappedSigner()
        {
            AccessTokenOwner accessTokenOwner = AccessTokenOwner.OfPlayerAccount(PlayerAccountId);
            FakeAccessTokenSigner fakeAccessTokenSigner = new FakeAccessTokenSigner(accessTokenOwner);
            BannedAccountTokenSigner bannedAccountTokenSigner = new BannedAccountTokenSigner(
                fakeAccessTokenSigner,
                CreateBannedPlayerAccounts());

            AccessToken accessToken = bannedAccountTokenSigner.Sign(accessTokenOwner, s_moment, s_moment.Add(s_tokenLifetime));

            Assert.AreSame(fakeAccessTokenSigner.SignedAccessToken, accessToken);
        }

        private static BannedAccountTokenSigner CreateSigner(AccessTokenOwner accessTokenOwner)
        {
            return new BannedAccountTokenSigner(new FakeAccessTokenSigner(accessTokenOwner), CreateBannedPlayerAccounts());
        }

        private static BannedPlayerAccounts CreateBannedPlayerAccounts()
        {
            return new BannedPlayerAccounts(new[] { BannedPlayerAccountId });
        }
    }
}
