using System;

using GinRummy.Domain.Entities.SocialCommunication;

namespace GinRummy.Domain.Entities.PlayerModeration.Reports
{
    public class ReportedMessage
    {
        public ReportedMessage(string content, DateTime sentAt, MessageChannel origin)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            SentAt = sentAt;
            Origin = origin;
        }

        public string Content { get; private set; }
        public DateTime SentAt { get; private set; }
        public MessageChannel Origin { get; private set; }
    }
}
