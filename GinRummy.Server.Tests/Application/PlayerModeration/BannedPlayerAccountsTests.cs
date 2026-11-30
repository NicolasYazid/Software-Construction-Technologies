using System;

using GinRummy.Application.UseCases.PlayerModeration;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.PlayerModeration
{
    [TestFixture]
    public class BannedPlayerAccountsTests
    {
        private const int LoadedPlayerAccountId = 7;
        private const int UnknownPlayerAccountId = 8;

        [Test]
        public void Test_Constructor_NullIds_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new BannedPlayerAccounts(null));
        }

        [Test]
        public void Test_IsBanned_LoadedPlayer_ReturnsTrue()
        {
            BannedPlayerAccounts bannedPlayerAccounts = new BannedPlayerAccounts(new[] { LoadedPlayerAccountId });

            bool isBanned = bannedPlayerAccounts.IsBanned(LoadedPlayerAccountId);

            Assert.IsTrue(isBanned);
        }

        [Test]
        public void Test_IsBanned_UnknownPlayer_ReturnsFalse()
        {
            BannedPlayerAccounts bannedPlayerAccounts = new BannedPlayerAccounts(new[] { LoadedPlayerAccountId });

            bool isBanned = bannedPlayerAccounts.IsBanned(UnknownPlayerAccountId);

            Assert.IsFalse(isBanned);
        }

        [Test]
        public void Test_AddPlayer_NewPlayer_BansThePlayer()
        {
            BannedPlayerAccounts bannedPlayerAccounts = new BannedPlayerAccounts(new[] { LoadedPlayerAccountId });

            bannedPlayerAccounts.AddPlayer(UnknownPlayerAccountId);

            Assert.IsTrue(bannedPlayerAccounts.IsBanned(UnknownPlayerAccountId));
        }
    }
}
