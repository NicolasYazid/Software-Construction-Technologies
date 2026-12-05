using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;

namespace GinRummy.Application.Ports.PlayerModeration
{
    public interface IPlayerModerationAnnouncer
    {
        void AnnounceWarningReceived(Report report);

        void AnnounceSanctionReceived(Sanction sanction);

        void AnnounceAccountBanned(PermanentBan permanentBan);
    }
}
