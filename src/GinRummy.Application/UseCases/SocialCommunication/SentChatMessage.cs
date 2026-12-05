using System;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.SocialCommunication;

namespace GinRummy.Application.UseCases.SocialCommunication
{
    public class SentChatMessage
    {
        private SentChatMessage(PlayerAccount authorPlayerAccount, string content, MessageChannel channel)
        {
            MessageId = Guid.NewGuid();
            AuthorPlayerAccount = authorPlayerAccount;
            Content = content;
            Channel = channel;
        }

        public Guid MessageId { get; private set; }
        public PlayerAccount AuthorPlayerAccount { get; private set; }
        public string Content { get; private set; }
        public MessageChannel Channel { get; private set; }
        public int? MatchSessionId { get; private set; }
        public PlayerAccount AddresseePlayerAccount { get; private set; }
        public DateTime SentAt { get; private set; }

        public static SentChatMessage ForLobby(PlayerAccount authorPlayerAccount, string content)
        {
            if (authorPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(authorPlayerAccount));
            }

            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            return new SentChatMessage(authorPlayerAccount, content, MessageChannel.Lobby);
        }

        public static SentChatMessage ForMatch(PlayerAccount authorPlayerAccount, string content, int matchSessionId)
        {
            if (authorPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(authorPlayerAccount));
            }

            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            SentChatMessage matchMessage = new SentChatMessage(authorPlayerAccount, content, MessageChannel.Match);
            matchMessage.MatchSessionId = matchSessionId;

            return matchMessage;
        }

        public static SentChatMessage ForFriend(PlayerAccount authorPlayerAccount, string content, PlayerAccount friendPlayerAccount)
        {
            if (authorPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(authorPlayerAccount));
            }

            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            if (friendPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(friendPlayerAccount));
            }

            SentChatMessage friendMessage = new SentChatMessage(authorPlayerAccount, content, MessageChannel.Friend);
            friendMessage.AddresseePlayerAccount = friendPlayerAccount;

            return friendMessage;
        }

        public void AssignSentAt(DateTime sentAt)
        {
            SentAt = sentAt;
        }
    }
}
