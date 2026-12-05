using System;

using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;

namespace GinRummy.Domain.Entities.PlayerCareer.Leaderboards
{
    public class LeaderboardPlayerPosition
    {
        public LeaderboardPlayerPosition(int place, int publicTag, PlayerStatistics playerStatistics, RankedUsername rankedUsername)
        {
            if (rankedUsername == null)
            {
                throw new ArgumentNullException(nameof(rankedUsername));
            }

            Place = place;
            PublicTag = publicTag;
            PlayerStatistics = playerStatistics ?? throw new ArgumentNullException(nameof(playerStatistics));
            Username = rankedUsername.Username ?? throw new ArgumentNullException(nameof(rankedUsername));
            Rank = rankedUsername.Rank;
        }

        public int Place { get; private set; }

        public int PublicTag { get; private set; }

        public PlayerStatistics PlayerStatistics { get; private set; }

        public string Username { get; private set; }

        public Rank Rank { get; private set; }
    }
}
