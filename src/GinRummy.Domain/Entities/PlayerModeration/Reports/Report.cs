using System;

namespace GinRummy.Domain.Entities.PlayerModeration.Reports
{
    public class Report
    {
        public const int OriginMaxLength = 20;

        public Report(int reporterPlayerAccountId, int reportedPlayerAccountId, ReportedMessage reportedMessage)
        {
            if (reportedMessage == null)
            {
                throw new ArgumentNullException(nameof(reportedMessage));
            }

            ReporterPlayerAccountId = reporterPlayerAccountId;
            ReportedPlayerAccountId = reportedPlayerAccountId;
            ReportedContent = reportedMessage.Content;
            MessageSentAt = reportedMessage.SentAt;
            Origin = reportedMessage.Origin.ToString();
        }

        protected Report()
        {
        }

        public int ReportId { get; private set; }
        public int ReporterPlayerAccountId { get; private set; }
        public int ReportedPlayerAccountId { get; private set; }
        public string ReportedContent { get; private set; }
        public DateTime MessageSentAt { get; private set; }
        public string Origin { get; private set; }
        public DateTime CreatedAt { get; private set; }
    }
}
