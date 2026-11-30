using GinRummy.Domain.Entities.PlayerModeration;

namespace GinRummy.Application.Ports.PlayerModeration
{
    public interface IPlayerModerationAnnouncer
    {
        void AnnounceWarningReceived(Report report);

        void AnnounceAccountBanned(PermanentBan permanentBan);
    }
}
