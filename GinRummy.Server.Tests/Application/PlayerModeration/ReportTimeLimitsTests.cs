using System;

using GinRummy.Application.UseCases.PlayerModeration;
using GinRummy.Domain.Entities.PlayerModeration;
using GinRummy.Server.Tests.Application.Friendships;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.PlayerModeration
{
    [TestFixture]
    public class ReportTimeLimitsTests
    {
        private const int ReporterId = 1;
        private const int OtherReporterId = 2;

        private static readonly DateTime s_startMoment = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
        private static readonly TimeSpan s_oneSecond = TimeSpan.FromSeconds(1);

        private FakeClock _fakeClock;
        private ReportTimeLimits _reportTimeLimits;

        [SetUp]
        public void SetUp()
        {
            _fakeClock = new FakeClock(s_startMoment);
            _reportTimeLimits = new ReportTimeLimits(_fakeClock);
        }

        [Test]
        public void Test_CanSendAnotherReport_NoReportSent_ReturnsTrue()
        {
            bool canSendAnotherReport = _reportTimeLimits.CanSendAnotherReport(ReporterId);

            Assert.IsTrue(canSendAnotherReport);
        }

        [Test]
        public void Test_CanSendAnotherReport_OneReportLessThanLimit_ReturnsTrue()
        {
            RegisterSentReports(ReporterId, ModerationRules.MaxReportsPerPeriod - 1);

            bool canSendAnotherReport = _reportTimeLimits.CanSendAnotherReport(ReporterId);

            Assert.IsTrue(canSendAnotherReport);
        }

        [Test]
        public void Test_CanSendAnotherReport_LimitReachedWithinOneMinute_ReturnsFalse()
        {
            RegisterSentReports(ReporterId, ModerationRules.MaxReportsPerPeriod);

            bool canSendAnotherReport = _reportTimeLimits.CanSendAnotherReport(ReporterId);

            Assert.IsFalse(canSendAnotherReport);
        }

        [Test]
        public void Test_CanSendAnotherReport_LimitReachedOneSecondBeforeMinutePasses_ReturnsFalse()
        {
            RegisterSentReports(ReporterId, ModerationRules.MaxReportsPerPeriod);
            _fakeClock.MoveForward(ModerationRules.ReportCountingPeriod.Subtract(s_oneSecond));

            bool canSendAnotherReport = _reportTimeLimits.CanSendAnotherReport(ReporterId);

            Assert.IsFalse(canSendAnotherReport);
        }

        [Test]
        public void Test_CanSendAnotherReport_LimitReachedAndOneMinutePassed_ReturnsTrue()
        {
            RegisterSentReports(ReporterId, ModerationRules.MaxReportsPerPeriod);
            _fakeClock.MoveForward(ModerationRules.ReportCountingPeriod);

            bool canSendAnotherReport = _reportTimeLimits.CanSendAnotherReport(ReporterId);

            Assert.IsTrue(canSendAnotherReport);
        }

        [Test]
        public void Test_CanSendAnotherReport_LimitReachedByAnotherReporter_ReturnsTrue()
        {
            RegisterSentReports(OtherReporterId, ModerationRules.MaxReportsPerPeriod);

            bool canSendAnotherReport = _reportTimeLimits.CanSendAnotherReport(ReporterId);

            Assert.IsTrue(canSendAnotherReport);
        }

        [Test]
        public void Test_RegisterSentReport_AnyMoment_ReturnsTheCurrentMoment()
        {
            DateTime sentAt = _reportTimeLimits.RegisterSentReport(ReporterId);

            Assert.AreEqual(s_startMoment, sentAt);
        }

        private void RegisterSentReports(int reporterId, int reportsCount)
        {
            for (int i = 0; i < reportsCount; i++)
            {
                _reportTimeLimits.RegisterSentReport(reporterId);
            }
        }
    }
}
