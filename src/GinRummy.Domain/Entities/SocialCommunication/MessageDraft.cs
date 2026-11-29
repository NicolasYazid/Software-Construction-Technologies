namespace GinRummy.Domain.Entities.SocialCommunication
{
    public class MessageDraft
    {
        public MessageDraft(string content, MessageChannel channel, int? matchSessionId)
        {
            Content = content;
            Channel = channel;
            MatchSessionId = matchSessionId;
        }

        public string Content { get; private set; }

        public MessageChannel Channel { get; private set; }

        public int? MatchSessionId { get; private set; }
    }
}
