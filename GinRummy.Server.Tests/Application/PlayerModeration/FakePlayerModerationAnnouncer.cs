using System.Collections.Generic;

using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Domain.Entities.PlayerModeration;

namespace GinRummy.Server.Tests.Application.PlayerModeration
{
    public class FakePlayerModerationAnnouncer : IPlayerModerationAnnouncer
    {
        public FakePlayerModerationAnnouncer()
        {
            WarnedPlayerIds = new List<int>();
            BannedPlayerIds = new List<int>();
        }

        public IList<int> WarnedPlayerIds { get; private set; }
        public IList<int> BannedPlayerIds { get; private set; }

        public void AnnounceWarningReceived(Report report)
        {
            WarnedPlayerIds.Add(report.ReportedPlayerAccountId);
        }

        public void AnnounceAccountBanned(PermanentBan permanentBan)
        {
            BannedPlayerIds.Add(permanentBan.PlayerAccountId);
        }
    }
}
