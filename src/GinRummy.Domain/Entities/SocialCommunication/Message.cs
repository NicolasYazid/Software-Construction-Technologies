using System;

using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Domain.Entities.SocialCommunication
{
    public class Message
    {
        public const int ContentMaxLength = 300;
        public const int ChannelNameMaxLength = 20;

        public Message(int playerAccountId, MessageDraft draft, DateTime sentAt)
        {
            if (draft == null)
            {
                throw new ArgumentNullException(nameof(draft));
            }

            ValidatePlayerAccountId(playerAccountId);
            ValidateContent(draft.Content);
            ValidateChannel(draft.Channel, draft.MatchSessionId);

            PlayerAccountId = playerAccountId;
            Content = draft.Content;
            ChannelName = draft.Channel.ToString();
            MatchSessionId = draft.MatchSessionId;
            SentAt = sentAt;
        }

        protected Message()
        {
        }

        public int MessageId { get; private set; }
        public int PlayerAccountId { get; private set; }
        public string Content { get; private set; }
        public string ChannelName { get; private set; }
        public int? MatchSessionId { get; private set; }
        public DateTime SentAt { get; private set; }
        public virtual PlayerAccount PlayerAccount { get; private set; }

        public MessageChannel Channel
        {
            get { return (MessageChannel)Enum.Parse(typeof(MessageChannel), ChannelName); }
        }

        private static void ValidatePlayerAccountId(int playerAccountId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentException("Player account id must be positive.", nameof(playerAccountId));
            }
        }

        private static void ValidateContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Content is required.", nameof(content));
            }

            if (content.Length > ContentMaxLength)
            {
                throw new ArgumentException("Content is too long.", nameof(content));
            }
        }

        private static void ValidateChannel(MessageChannel channel, int? matchSessionId)
        {
            if (!Enum.IsDefined(typeof(MessageChannel), channel))
            {
                throw new ArgumentOutOfRangeException(nameof(channel), "Channel is not valid.");
            }

            bool isMatchWithoutSession = (channel == MessageChannel.Match) && !matchSessionId.HasValue ? true : false;
            bool isOtherChannelWithSession = (channel != MessageChannel.Match) && matchSessionId.HasValue ? true : false;
            if (isMatchWithoutSession || isOtherChannelWithSession)
            {
                throw new ArgumentException("The match session must be set only for match messages.", nameof(matchSessionId));
            }
        }
    }
}
