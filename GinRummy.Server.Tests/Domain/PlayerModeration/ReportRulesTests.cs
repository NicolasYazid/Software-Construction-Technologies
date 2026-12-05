using System;
using System.Collections.Generic;

using GinRummy.Domain.Entities.PlayerModeration.ProhibitedWords;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerModeration
{
    [TestFixture]
    public class ReportRulesTests
    {
        private const int ReporterId = 1;
        private const int AuthorId = 2;
        private const string ReportedContent = "Good game";

        [Test]
        public void Test_CheckReportedMessage_OwnMessage_ReturnsOwnMessage()
        {
            ReportMessageResult reportMessageResult = ReportRules.CheckReportedMessage(ReporterId, ReporterId, true);

            Assert.AreEqual(ReportMessageResult.OwnMessage, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedMessage_MessageNotVisibleToReporter_ReturnsMessageNotVisible()
        {
            ReportMessageResult reportMessageResult = ReportRules.CheckReportedMessage(ReporterId, AuthorId, false);

            Assert.AreEqual(ReportMessageResult.MessageNotVisible, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedMessage_VisibleMessageOfAnotherPlayer_ReturnsAccepted()
        {
            ReportMessageResult reportMessageResult = ReportRules.CheckReportedMessage(ReporterId, AuthorId, true);

            Assert.AreEqual(ReportMessageResult.Accepted, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedContent_NoProhibitedWords_ReturnsNoProhibitedWord()
        {
            List<ProhibitedWord> prohibitedWords = new List<ProhibitedWord>();

            ReportMessageResult reportMessageResult = ReportRules.CheckReportedContent(ReportedContent, prohibitedWords);

            Assert.AreEqual(ReportMessageResult.NoProhibitedWord, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedContent_NullProhibitedWords_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => ReportRules.CheckReportedContent(ReportedContent, null));
        }
    }
}
