using System;

using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerModeration
{
    [TestFixture]
    public class SanctionTests
    {
        private const int PlayerAccountId = 7;
        private const int ReportId = 1;

        private static readonly DateTime s_createdAt = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
        private static readonly TimeSpan s_oneSecond = TimeSpan.FromSeconds(1);

        [Test]
        public void Test_Constructor_WarningOfAPlayer_KeepsThePlayer()
        {
            Sanction sanction = CreateSanction(MessageChannel.Lobby);

            Assert.AreEqual(PlayerAccountId, sanction.PlayerAccountId);
        }

        [Test]
        public void Test_Constructor_AnyOrigin_UsesTheSanctionReasonKey()
        {
            Sanction sanction = CreateSanction(MessageChannel.Lobby);

            Assert.AreEqual(SanctionRules.SanctionReasonKey, sanction.ReasonKey);
        }

        [Test]
        public void Test_Constructor_FriendOrigin_UsesTheAllChatsMessageKey()
        {
            Sanction sanction = CreateSanction(MessageChannel.Friend);

            Assert.AreEqual(SanctionRules.SanctionMessageAllChatsKey, sanction.MessageKey);
        }

        [Test]
        public void Test_Constructor_MatchOrigin_UsesTheLobbyAndMatchMessageKey()
        {
            Sanction sanction = CreateSanction(MessageChannel.Match);

            Assert.AreEqual(SanctionRules.SanctionMessageLobbyAndMatchKey, sanction.MessageKey);
        }

        [Test]
        public void Test_Constructor_NullWarning_ThrowsArgumentNullException()
        {
            SanctionSchedule sanctionSchedule = SanctionSchedule.ScheduleAfter(s_createdAt, null);

            Assert.Throws<ArgumentNullException>(() => new Sanction(null, MessageChannel.Lobby, sanctionSchedule));
        }

        [Test]
        public void Test_Constructor_NullSchedule_ThrowsArgumentNullException()
        {
            Warning warning = new Warning(PlayerAccountId, ReportId, s_createdAt);

            Assert.Throws<ArgumentNullException>(() => new Sanction(warning, MessageChannel.Lobby, null));
        }

        [Test]
        public void Test_IsActiveAt_MomentBeforeTheStart_ReturnsFalse()
        {
            Sanction sanction = CreateSanction(MessageChannel.Lobby);

            bool isActive = sanction.IsActiveAt(sanction.StartsAt.Subtract(s_oneSecond));

            Assert.IsFalse(isActive);
        }

        [Test]
        public void Test_IsActiveAt_MomentOfTheStart_ReturnsTrue()
        {
            Sanction sanction = CreateSanction(MessageChannel.Lobby);

            bool isActive = sanction.IsActiveAt(sanction.StartsAt);

            Assert.IsTrue(isActive);
        }

        [Test]
        public void Test_IsActiveAt_OneSecondBeforeTheEnd_ReturnsTrue()
        {
            Sanction sanction = CreateSanction(MessageChannel.Lobby);

            bool isActive = sanction.IsActiveAt(sanction.EndsAt.Subtract(s_oneSecond));

            Assert.IsTrue(isActive);
        }

        [Test]
        public void Test_IsActiveAt_MomentOfTheEnd_ReturnsFalse()
        {
            Sanction sanction = CreateSanction(MessageChannel.Lobby);

            bool isActive = sanction.IsActiveAt(sanction.EndsAt);

            Assert.IsFalse(isActive);
        }

        private static Sanction CreateSanction(MessageChannel origin)
        {
            Warning warning = new Warning(PlayerAccountId, ReportId, s_createdAt);

            return new Sanction(warning, origin, SanctionSchedule.ScheduleAfter(s_createdAt, null));
        }
    }
}
