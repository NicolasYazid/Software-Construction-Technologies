using System;

namespace GinRummy.Domain.Entities.PlayerModeration
{
    public class Report
    {
        public const int OriginMaxLength = 20;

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
