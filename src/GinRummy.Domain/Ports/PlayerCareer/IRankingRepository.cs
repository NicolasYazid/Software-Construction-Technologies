using System.Collections.Generic;

using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;

namespace GinRummy.Domain.Ports.PlayerCareer
{
    public interface IRankingRepository
    {
        IList<PlayerStatistics> GetStatisticsRankedByScore();

        IDictionary<int, string> GetUsernamesByPlayerAccountId();

        IList<Rank> GetAllRanks();

        IList<PlayerStatistics> GetStatisticsOfPlayers(IList<int> playerAccountIds);

        IDictionary<int, string> GetUsernamesOfPlayers(IList<int> playerAccountIds);

        IDictionary<int, int> GetPublicTagsOfPlayers(IList<int> playerAccountIds);
    }
}
