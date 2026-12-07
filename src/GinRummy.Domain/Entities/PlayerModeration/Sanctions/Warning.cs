using System;

namespace GinRummy.Domain.Entities.PlayerModeration.Sanctions
{
    public class Warning
    {
        public Warning(int playerAccountId, int reportId, DateTime issuedAt)
        {
            ValidatePlayerAccountAndReportIds(playerAccountId, reportId);

            PlayerAccountId = playerAccountId;
            ReportId = reportId;
            IssuedAt = issuedAt;
        }

        protected Warning()
        {
        }

        public int WarningId { get; private set; }
        public int PlayerAccountId { get; private set; }
        public int ReportId { get; private set; }
        public DateTime IssuedAt { get; private set; }

        private static void ValidatePlayerAccountAndReportIds(int playerAccountId, int reportId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account that receives the warning must be positive.");
            }

            if (reportId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(reportId),
                    "The ID of the report that caused the warning must be positive.");
            }
        }
    }
}
