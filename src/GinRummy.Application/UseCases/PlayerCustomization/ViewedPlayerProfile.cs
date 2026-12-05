using System;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;

namespace GinRummy.Application.UseCases.PlayerCustomization
{
    public class ViewedPlayerProfile
    {
        public ViewedPlayerProfile(PlayerAccount playerAccount, PlayerStatistics playerStatistics, Rank rank)
        {
            PlayerAccount = playerAccount ?? throw new ArgumentNullException(nameof(playerAccount));
            PlayerStatistics = playerStatistics ?? throw new ArgumentNullException(nameof(playerStatistics));
            Rank = rank;
        }

        public PlayerAccount PlayerAccount { get; private set; }

        public PlayerStatistics PlayerStatistics { get; private set; }

        public Rank Rank { get; private set; }
    }
}
