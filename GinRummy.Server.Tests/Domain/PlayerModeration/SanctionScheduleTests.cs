using System;

using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerModeration
{
    [TestFixture]
    public class SanctionScheduleTests
    {
        private const int PlayerAccountId = 1;
        private const int ReportId = 1;

        private static readonly DateTime s_createdAt = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
        private static readonly TimeSpan s_oneMinute = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan s_tenMinutes = TimeSpan.FromMinutes(10);

        [Test]
        public void Test_ScheduleAfter_NoLatestSanction_KeepsTheCreationMoment()
        {
            SanctionSchedule sanctionSchedule = SanctionSchedule.ScheduleAfter(s_createdAt, null);

            Assert.AreEqual(s_createdAt, sanctionSchedule.CreatedAt);
        }

        [Test]
        public void Test_ScheduleAfter_NoLatestSanction_StartsWhenCreated()
        {
            SanctionSchedule sanctionSchedule = SanctionSchedule.ScheduleAfter(s_createdAt, null);

            Assert.AreEqual(s_createdAt, sanctionSchedule.StartsAt);
        }

        [Test]
        public void Test_ScheduleAfter_NoLatestSanction_EndsAfterTheSanctionDuration()
        {
            SanctionSchedule sanctionSchedule = SanctionSchedule.ScheduleAfter(s_createdAt, null);

            Assert.AreEqual(s_createdAt.Add(SanctionRules.SanctionDuration), sanctionSchedule.EndsAt);
        }

        [Test]
        public void Test_ScheduleAfter_LatestSanctionStillActive_StartsWhenTheLatestEnds()
        {
            Sanction latestSanction = CreateSanction(s_createdAt.Subtract(s_oneMinute));

            SanctionSchedule sanctionSchedule = SanctionSchedule.ScheduleAfter(s_createdAt, latestSanction);

            Assert.AreEqual(latestSanction.EndsAt, sanctionSchedule.StartsAt);
        }

        [Test]
        public void Test_ScheduleAfter_LatestSanctionAlreadyEnded_StartsWhenCreated()
        {
            Sanction latestSanction = CreateSanction(s_createdAt.Subtract(s_tenMinutes));

            SanctionSchedule sanctionSchedule = SanctionSchedule.ScheduleAfter(s_createdAt, latestSanction);

            Assert.AreEqual(s_createdAt, sanctionSchedule.StartsAt);
        }

        private static Sanction CreateSanction(DateTime createdAt)
        {
            Warning warning = new Warning(PlayerAccountId, ReportId, createdAt);

            return new Sanction(warning, MessageChannel.Lobby, SanctionSchedule.ScheduleAfter(createdAt, null));
        }
    }
}
