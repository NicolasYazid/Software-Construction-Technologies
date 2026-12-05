using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.PlayerCareer.Statistics;

namespace GinRummy.Domain.Entities.PlayerCareer.Leaderboards
{
    public static class LeaderboardRules
    {
        public static IList<PlayerStatistics> OrderByLeaderboardRules(IList<PlayerStatistics> stats, IDictionary<int, string> usernames)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            if (usernames == null)
            {
                throw new ArgumentNullException(nameof(usernames));
            }

            IList<PlayerStatistics> orderedStats = stats
                .OrderByDescending(playerStats => playerStats.Wins)
                .ThenByDescending(playerStats => playerStats.Score)
                .ThenBy(playerStats => playerStats.Losses)
                .ThenBy(playerStats => usernames[playerStats.PlayerAccountId])
                .ToList();

            return orderedStats;
        }
    }
}
