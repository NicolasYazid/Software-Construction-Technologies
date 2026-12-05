using System;

using GinRummy.Application.UseCases.SocialCommunication;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.SocialCommunication
{
    [TestFixture]
    public class ChatAccessTests
    {
        private const int SanctionedPlayerId = 7;
        private const int ReportId = 1;

        private static readonly DateTime s_moment = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Test_ForAllowed_AnyPlayer_IsNotRestricted()
        {
            ChatAccess chatAccess = ChatAccess.ForAllowed();

            Assert.IsFalse(chatAccess.IsRestricted);
        }

        [Test]
        public void Test_ForRestricted_AnySanction_IsRestricted()
        {
            ChatAccess chatAccess = ChatAccess.ForRestricted(CreateSanction(MessageChannel.Lobby));

            Assert.IsTrue(chatAccess.IsRestricted);
        }

        [Test]
        public void Test_ForRestricted_AnySanction_KeepsTheEndOfTheSanction()
        {
            Sanction sanction = CreateSanction(MessageChannel.Lobby);

            ChatAccess chatAccess = ChatAccess.ForRestricted(sanction);

            Assert.AreEqual(sanction.EndsAt, chatAccess.RestrictionEndsAt);
        }

        [Test]
        public void Test_ForRestricted_FriendOrigin_BlocksTheFriendChat()
        {
            ChatAccess chatAccess = ChatAccess.ForRestricted(CreateSanction(MessageChannel.Friend));

            Assert.IsTrue(chatAccess.IsFriendChatBlocked);
        }

        [Test]
        public void Test_ForRestricted_LobbyOrigin_LeavesTheFriendChatOpen()
        {
            ChatAccess chatAccess = ChatAccess.ForRestricted(CreateSanction(MessageChannel.Lobby));

            Assert.IsFalse(chatAccess.IsFriendChatBlocked);
        }

        [Test]
        public void Test_ForRestricted_NullSanction_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => ChatAccess.ForRestricted(null));
        }

        private static Sanction CreateSanction(MessageChannel origin)
        {
            Warning warning = new Warning(SanctionedPlayerId, ReportId, s_moment);

            return new Sanction(warning, origin, SanctionSchedule.ScheduleAfter(s_moment, null));
        }
    }
}
