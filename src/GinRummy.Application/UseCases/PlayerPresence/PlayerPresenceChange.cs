using System;

using GinRummy.Domain.Entities.PlayerPresence;

namespace GinRummy.Application.UseCases.PlayerPresence
{
    public class PlayerPresenceChange
    {
        public PlayerPresenceChange(RankedPlayer player, PlayerPresenceState playerPresenceState, bool isFriend)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            PlayerPresenceState = playerPresenceState;
            IsFriend = isFriend;
        }

        public RankedPlayer Player { get; private set; }

        public PlayerPresenceState PlayerPresenceState { get; private set; }

        public bool IsFriend { get; private set; }
    }
}
