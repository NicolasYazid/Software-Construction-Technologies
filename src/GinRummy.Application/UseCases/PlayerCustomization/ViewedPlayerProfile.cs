using System;

using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Entities.PlayerCareer;
using GinRummy.Domain.Entities.PlayerCustomization;

namespace GinRummy.Application.UseCases.PlayerCustomization
{
    public class ViewedPlayerProfile
    {
        public ViewedPlayerProfile(PlayerAccount playerAccount, PlayerProfile profile, PlayerStats stats, Rank rank)
        {
            PlayerAccount = playerAccount ?? throw new ArgumentNullException(nameof(playerAccount));
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            Stats = stats ?? throw new ArgumentNullException(nameof(stats));
            Rank = rank;
        }

        public PlayerAccount PlayerAccount { get; private set; }

        public PlayerProfile Profile { get; private set; }

        public PlayerStats Stats { get; private set; }

        public Rank Rank { get; private set; }
    }
}
