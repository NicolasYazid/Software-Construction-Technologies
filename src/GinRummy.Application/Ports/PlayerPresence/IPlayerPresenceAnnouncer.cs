using GinRummy.Application.UseCases.PlayerPresence;
using GinRummy.Domain.Entities.Accounts.AccessTokens;

namespace GinRummy.Application.Ports.PlayerPresence
{
    public interface IPlayerPresenceAnnouncer
    {
        void SendCurrentPresenceStateOfPlayers(AccessTokenOwner playerToNotify, PlayersByState lists);

        void SendPlayerPresenceChange(AccessTokenOwner playerToNotify, PlayerPresenceChange change);

        void AnnouncePlayerProfileChange(int publicTag, string username);
    }
}
