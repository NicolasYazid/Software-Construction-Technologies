using System.Collections.Generic;

using GinRummy.Application.UseCases.PlayerPresence;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.PlayerPresence;

namespace GinRummy.Application.Ports.PlayerPresence
{
    public interface IPlayerPresenceOrchestrator
    {
        AccessTokenOwner IdentifyByAccessToken(string accessToken);

        void AnnouncePlayerState(
            AccessTokenOwner playerWithNewState,
            PlayerPresenceState playerPresenceState,
            IList<OnlinePlayer> onlinePlayers);

        void ReportCurrentPresenceStateOfPlayers(AccessTokenOwner subscriber, IList<OnlinePlayer> onlinePlayers);
    }
}
