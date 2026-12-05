using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.PlayerPresence;

namespace GinRummy.Application.UseCases.PlayerPresence
{
    public class OnlinePlayer
    {
        public OnlinePlayer(AccessTokenOwner accessTokenOwner, PlayerPresenceState playerPresenceState)
        {
            AccessTokenOwner = accessTokenOwner;
            PlayerPresenceState = playerPresenceState;
        }

        public AccessTokenOwner AccessTokenOwner { get; private set; }

        public PlayerPresenceState PlayerPresenceState { get; private set; }
    }
}
