using System;
using System.Collections.Generic;

using GinRummy.Domain.Entities.PlayerModeration;
using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerModeration
{
    [TestFixture]
    public class ModerationRulesTests
    {
        private const int ReporterId = 1;
        private const int AuthorId = 2;
        private const string ReportedContent = "Good game";
        private const int NoWarningsCount = 0;
        private const int FourthWarningsCount = 4;
        private const int SixthWarningsCount = 6;
        private const int FourthSanctionsCount = 4;
        private const int SixthSanctionsCount = 6;

        [Test]
        public void Test_CheckReportedMessage_OwnMessage_ReturnsOwnMessage()
        {
            ReportMessageResult reportMessageResult = ModerationRules.CheckReportedMessage(ReporterId, ReporterId, true);

            Assert.AreEqual(ReportMessageResult.OwnMessage, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedMessage_MessageNotVisibleToReporter_ReturnsMessageNotVisible()
        {
            ReportMessageResult reportMessageResult = ModerationRules.CheckReportedMessage(ReporterId, AuthorId, false);

            Assert.AreEqual(ReportMessageResult.MessageNotVisible, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedMessage_VisibleMessageOfAnotherPlayer_ReturnsAccepted()
        {
            ReportMessageResult reportMessageResult = ModerationRules.CheckReportedMessage(ReporterId, AuthorId, true);

            Assert.AreEqual(ReportMessageResult.Accepted, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedContent_NoProhibitedWords_ReturnsNoProhibitedWord()
        {
            List<ProhibitedWord> prohibitedWords = new List<ProhibitedWord>();

            ReportMessageResult reportMessageResult = ModerationRules.CheckReportedContent(ReportedContent, prohibitedWords);

            Assert.AreEqual(ReportMessageResult.NoProhibitedWord, reportMessageResult);
        }

        [Test]
        public void Test_CheckReportedContent_NullProhibitedWords_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => ModerationRules.CheckReportedContent(ReportedContent, null));
        }

        [Test]
        public void Test_IsSanctionDue_NoWarnings_ReturnsFalse()
        {
            bool isSanctionDue = ModerationRules.IsSanctionDue(NoWarningsCount);

            Assert.IsFalse(isSanctionDue);
        }

        [Test]
        public void Test_IsSanctionDue_ThirdWarning_ReturnsTrue()
        {
            bool isSanctionDue = ModerationRules.IsSanctionDue(ModerationRules.WarningsPerSanction);

            Assert.IsTrue(isSanctionDue);
        }

        [Test]
        public void Test_IsSanctionDue_FourthWarning_ReturnsFalse()
        {
            bool isSanctionDue = ModerationRules.IsSanctionDue(FourthWarningsCount);

            Assert.IsFalse(isSanctionDue);
        }

        [Test]
        public void Test_IsSanctionDue_SixthWarning_ReturnsTrue()
        {
            bool isSanctionDue = ModerationRules.IsSanctionDue(SixthWarningsCount);

            Assert.IsTrue(isSanctionDue);
        }

        [Test]
        public void Test_IsPermanentBanDue_FifthSanction_ReturnsTrue()
        {
            bool isPermanentBanDue = ModerationRules.IsPermanentBanDue(ModerationRules.SanctionsPerPermanentBan);

            Assert.IsTrue(isPermanentBanDue);
        }

        [Test]
        public void Test_IsPermanentBanDue_FourthSanction_ReturnsFalse()
        {
            bool isPermanentBanDue = ModerationRules.IsPermanentBanDue(FourthSanctionsCount);

            Assert.IsFalse(isPermanentBanDue);
        }

        [Test]
        public void Test_IsPermanentBanDue_SixthSanction_ReturnsFalse()
        {
            bool isPermanentBanDue = ModerationRules.IsPermanentBanDue(SixthSanctionsCount);

            Assert.IsFalse(isPermanentBanDue);
        }

        [Test]
        public void Test_FindSanctionMessageKey_FriendOrigin_ReturnsAllChatsKey()
        {
            string messageKey = ModerationRules.FindSanctionMessageKey(MessageChannel.Friend);

            Assert.AreEqual(ModerationRules.SanctionMessageAllChatsKey, messageKey);
        }

        [Test]
        public void Test_FindSanctionMessageKey_LobbyOrigin_ReturnsLobbyAndMatchKey()
        {
            string messageKey = ModerationRules.FindSanctionMessageKey(MessageChannel.Lobby);

            Assert.AreEqual(ModerationRules.SanctionMessageLobbyAndMatchKey, messageKey);
        }

        [Test]
        public void Test_FindSanctionMessageKey_MatchOrigin_ReturnsLobbyAndMatchKey()
        {
            string messageKey = ModerationRules.FindSanctionMessageKey(MessageChannel.Match);

            Assert.AreEqual(ModerationRules.SanctionMessageLobbyAndMatchKey, messageKey);
        }
    }
}
