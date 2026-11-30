using System;

using GinRummy.Domain.Entities.SocialCommunication;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.SocialCommunication
{
    [TestFixture]
    public class MessageTests
    {
        private const int AuthorId = 1;
        private const int MatchSessionId = 7;
        private const string MessageContent = "Hola";

        private static readonly DateTime s_sentAtMoment = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Test_Constructor_FriendMessageWithoutMatchSession_KeepsFriendChannel()
        {
            Message friendMessage = CreateMessage(MessageChannel.Friend, null);

            Assert.AreEqual(MessageChannel.Friend, friendMessage.Channel);
        }

        [Test]
        public void Test_Constructor_FriendMessageWithMatchSession_ThrowsArgumentException()
        {
            TestDelegate createMessage = () => CreateMessage(MessageChannel.Friend, MatchSessionId);

            Assert.Throws<ArgumentException>(createMessage);
        }

        [Test]
        public void Test_Constructor_LobbyMessageWithoutMatchSession_KeepsLobbyChannel()
        {
            Message lobbyMessage = CreateMessage(MessageChannel.Lobby, null);

            Assert.AreEqual(MessageChannel.Lobby, lobbyMessage.Channel);
        }

        [Test]
        public void Test_Constructor_LobbyMessageWithMatchSession_ThrowsArgumentException()
        {
            TestDelegate createMessage = () => CreateMessage(MessageChannel.Lobby, MatchSessionId);

            Assert.Throws<ArgumentException>(createMessage);
        }

        [Test]
        public void Test_Constructor_MatchMessageWithMatchSession_KeepsMatchSession()
        {
            Message matchMessage = CreateMessage(MessageChannel.Match, MatchSessionId);

            Assert.AreEqual(MatchSessionId, matchMessage.MatchSessionId);
        }

        [Test]
        public void Test_Constructor_MatchMessageWithoutMatchSession_ThrowsArgumentException()
        {
            TestDelegate createMessage = () => CreateMessage(MessageChannel.Match, null);

            Assert.Throws<ArgumentException>(createMessage);
        }

        private static Message CreateMessage(MessageChannel channel, int? matchSessionId)
        {
            MessageDraft messageDraft = new MessageDraft(MessageContent, channel, matchSessionId);

            return new Message(AuthorId, messageDraft, s_sentAtMoment);
        }
    }
}
