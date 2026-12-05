using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.PlayerCareer.Statistics;

namespace GinRummy.Domain.Entities.PlayerCareer.Leaderboards
{
    public static class LeaderboardRules
    {
        public static IList<PlayerStatistics> OrderByLeaderboardRules(
            IList<PlayerStatistics> allPlayerStatistics,
            IDictionary<int, string> usernames)
        {
            if (allPlayerStatistics == null)
            {
                throw new ArgumentNullException(nameof(allPlayerStatistics));
            }

            if (usernames == null)
            {
                throw new ArgumentNullException(nameof(usernames));
            }

            IList<PlayerStatistics> orderedPlayerStatistics = allPlayerStatistics
                .OrderByDescending(playerStatistics => playerStatistics.Wins)
                .ThenByDescending(playerStatistics => playerStatistics.Score)
                .ThenBy(playerStatistics => playerStatistics.Losses)
                .ThenBy(playerStatistics => usernames[playerStatistics.PlayerAccountId])
                .ToList();

            return orderedPlayerStatistics;
        }
    }
}
