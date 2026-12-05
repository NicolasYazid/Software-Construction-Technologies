using System;

using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerModeration
{
    [TestFixture]
    public class PermanentBanTests
    {
        private const int PlayerAccountId = 7;
        private const int ReportId = 1;

        private static readonly DateTime s_createdAt = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Test_Constructor_SanctionOfAPlayer_KeepsThePlayer()
        {
            PermanentBan permanentBan = new PermanentBan(CreateSanction(), s_createdAt);

            Assert.AreEqual(PlayerAccountId, permanentBan.PlayerAccountId);
        }

        [Test]
        public void Test_Constructor_AnySanction_UsesTheBanReasonKey()
        {
            PermanentBan permanentBan = new PermanentBan(CreateSanction(), s_createdAt);

            Assert.AreEqual(SanctionRules.BanReasonKey, permanentBan.ReasonKey);
        }

        [Test]
        public void Test_Constructor_AnySanction_UsesTheBanMessageKey()
        {
            PermanentBan permanentBan = new PermanentBan(CreateSanction(), s_createdAt);

            Assert.AreEqual(SanctionRules.BanMessageKey, permanentBan.MessageKey);
        }

        [Test]
        public void Test_Constructor_AnySanction_KeepsTheCreationMoment()
        {
            PermanentBan permanentBan = new PermanentBan(CreateSanction(), s_createdAt);

            Assert.AreEqual(s_createdAt, permanentBan.CreatedAt);
        }

        [Test]
        public void Test_Constructor_NullSanction_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new PermanentBan(null, s_createdAt));
        }

        private static Sanction CreateSanction()
        {
            Warning warning = new Warning(PlayerAccountId, ReportId, s_createdAt);

            return new Sanction(warning, MessageChannel.Lobby, SanctionSchedule.ScheduleAfter(s_createdAt, null));
        }
    }
}
