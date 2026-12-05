using System;

using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerModeration
{
    [TestFixture]
    public class ReportTests
    {
        private const int ReporterId = 1;
        private const int ReportedId = 2;
        private const string ReportedContent = "Good game";

        private static readonly DateTime s_messageSentAt = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Test_Constructor_ReportedMessage_KeepsTheReporter()
        {
            Report report = CreateReport(MessageChannel.Lobby);

            Assert.AreEqual(ReporterId, report.ReporterPlayerAccountId);
        }

        [Test]
        public void Test_Constructor_ReportedMessage_KeepsTheReportedPlayer()
        {
            Report report = CreateReport(MessageChannel.Lobby);

            Assert.AreEqual(ReportedId, report.ReportedPlayerAccountId);
        }

        [Test]
        public void Test_Constructor_ReportedMessage_KeepsTheContent()
        {
            Report report = CreateReport(MessageChannel.Lobby);

            Assert.AreEqual(ReportedContent, report.ReportedContent);
        }

        [Test]
        public void Test_Constructor_ReportedMessage_KeepsTheSendingMoment()
        {
            Report report = CreateReport(MessageChannel.Lobby);

            Assert.AreEqual(s_messageSentAt, report.MessageSentAt);
        }

        [Test]
        public void Test_Constructor_FriendMessage_KeepsTheFriendOrigin()
        {
            Report report = CreateReport(MessageChannel.Friend);

            Assert.AreEqual(MessageChannel.Friend.ToString(), report.Origin);
        }

        [Test]
        public void Test_Constructor_NullReportedMessage_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new Report(ReporterId, ReportedId, null));
        }

        [Test]
        public void Test_ReportedMessageConstructor_NullContent_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new ReportedMessage(null, s_messageSentAt, MessageChannel.Lobby));
        }

        private static Report CreateReport(MessageChannel origin)
        {
            ReportedMessage reportedMessage = new ReportedMessage(ReportedContent, s_messageSentAt, origin);

            return new Report(ReporterId, ReportedId, reportedMessage);
        }
    }
}
