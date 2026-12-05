using System;

using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerModeration
{
    [TestFixture]
    public class SanctionRulesTests
    {
        private const int NoWarningsCount = 0;
        private const int FourthWarningsCount = 4;
        private const int SixthWarningsCount = 6;
        private const int FourthSanctionsCount = 4;
        private const int SixthSanctionsCount = 6;
        private const int SanctionedPlayerId = 3;
        private const int ReportId = 4;

        private static readonly DateTime s_moment = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Test_IsSanctionDue_NoWarnings_ReturnsFalse()
        {
            bool isSanctionDue = SanctionRules.IsSanctionDue(NoWarningsCount);

            Assert.IsFalse(isSanctionDue);
        }

        [Test]
        public void Test_IsSanctionDue_ThirdWarning_ReturnsTrue()
        {
            bool isSanctionDue = SanctionRules.IsSanctionDue(SanctionRules.WarningsPerSanction);

            Assert.IsTrue(isSanctionDue);
        }

        [Test]
        public void Test_IsSanctionDue_FourthWarning_ReturnsFalse()
        {
            bool isSanctionDue = SanctionRules.IsSanctionDue(FourthWarningsCount);

            Assert.IsFalse(isSanctionDue);
        }

        [Test]
        public void Test_IsSanctionDue_SixthWarning_ReturnsTrue()
        {
            bool isSanctionDue = SanctionRules.IsSanctionDue(SixthWarningsCount);

            Assert.IsTrue(isSanctionDue);
        }

        [Test]
        public void Test_IsPermanentBanDue_FifthSanction_ReturnsTrue()
        {
            bool isPermanentBanDue = SanctionRules.IsPermanentBanDue(SanctionRules.SanctionsPerPermanentBan);

            Assert.IsTrue(isPermanentBanDue);
        }

        [Test]
        public void Test_IsPermanentBanDue_FourthSanction_ReturnsFalse()
        {
            bool isPermanentBanDue = SanctionRules.IsPermanentBanDue(FourthSanctionsCount);

            Assert.IsFalse(isPermanentBanDue);
        }

        [Test]
        public void Test_IsPermanentBanDue_SixthSanction_ReturnsFalse()
        {
            bool isPermanentBanDue = SanctionRules.IsPermanentBanDue(SixthSanctionsCount);

            Assert.IsFalse(isPermanentBanDue);
        }

        [Test]
        public void Test_FindSanctionMessageKey_FriendOrigin_ReturnsAllChatsKey()
        {
            string messageKey = SanctionRules.FindSanctionMessageKey(MessageChannel.Friend);

            Assert.AreEqual(SanctionRules.SanctionMessageAllChatsKey, messageKey);
        }

        [Test]
        public void Test_FindSanctionMessageKey_LobbyOrigin_ReturnsLobbyAndMatchKey()
        {
            string messageKey = SanctionRules.FindSanctionMessageKey(MessageChannel.Lobby);

            Assert.AreEqual(SanctionRules.SanctionMessageLobbyAndMatchKey, messageKey);
        }

        [Test]
        public void Test_FindSanctionMessageKey_MatchOrigin_ReturnsLobbyAndMatchKey()
        {
            string messageKey = SanctionRules.FindSanctionMessageKey(MessageChannel.Match);

            Assert.AreEqual(SanctionRules.SanctionMessageLobbyAndMatchKey, messageKey);
        }

        [Test]
        public void Test_IsChannelBlocked_FriendOriginAndFriendChannel_ReturnsTrue()
        {
            bool isChannelBlocked = SanctionRules.IsChannelBlocked(CreateSanction(MessageChannel.Friend), MessageChannel.Friend);

            Assert.IsTrue(isChannelBlocked);
        }

        [Test]
        public void Test_IsChannelBlocked_FriendOriginAndLobbyChannel_ReturnsTrue()
        {
            bool isChannelBlocked = SanctionRules.IsChannelBlocked(CreateSanction(MessageChannel.Friend), MessageChannel.Lobby);

            Assert.IsTrue(isChannelBlocked);
        }

        [Test]
        public void Test_IsChannelBlocked_LobbyOriginAndFriendChannel_ReturnsFalse()
        {
            bool isChannelBlocked = SanctionRules.IsChannelBlocked(CreateSanction(MessageChannel.Lobby), MessageChannel.Friend);

            Assert.IsFalse(isChannelBlocked);
        }

        [Test]
        public void Test_IsChannelBlocked_LobbyOriginAndMatchChannel_ReturnsTrue()
        {
            bool isChannelBlocked = SanctionRules.IsChannelBlocked(CreateSanction(MessageChannel.Lobby), MessageChannel.Match);

            Assert.IsTrue(isChannelBlocked);
        }

        [Test]
        public void Test_IsChannelBlocked_MatchOriginAndFriendChannel_ReturnsFalse()
        {
            bool isChannelBlocked = SanctionRules.IsChannelBlocked(CreateSanction(MessageChannel.Match), MessageChannel.Friend);

            Assert.IsFalse(isChannelBlocked);
        }

        [Test]
        public void Test_IsChannelBlocked_MatchOriginAndLobbyChannel_ReturnsTrue()
        {
            bool isChannelBlocked = SanctionRules.IsChannelBlocked(CreateSanction(MessageChannel.Match), MessageChannel.Lobby);

            Assert.IsTrue(isChannelBlocked);
        }

        [Test]
        public void Test_IsChannelBlocked_NullSanction_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => SanctionRules.IsChannelBlocked(null, MessageChannel.Lobby));
        }

        private static Sanction CreateSanction(MessageChannel origin)
        {
            Warning warning = new Warning(SanctionedPlayerId, ReportId, s_moment);

            return new Sanction(warning, origin, SanctionSchedule.ScheduleAfter(s_moment, null));
        }
    }
}
