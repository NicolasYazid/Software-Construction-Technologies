using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using GinRummy.Domain.Ports.PlayerCareer;

namespace GinRummy.Server.Tests.Application.PlayerCareer
{
    public class FakeRankingRepository : IRankingRepository
    {
        private readonly IList<PlayerStatistics> _stats;
        private readonly IDictionary<int, string> _usernames;
        private readonly IDictionary<int, int> _publicTags;

        public FakeRankingRepository(IList<PlayerStatistics> stats, IDictionary<int, string> usernames, IDictionary<int, int> publicTags)
        {
            _stats = stats;
            _usernames = usernames;
            _publicTags = publicTags;
        }

        public IList<PlayerStatistics> GetStatsRankedByScore()
        {
            return _stats;
        }

        public IDictionary<int, string> GetUsernamesByPlayerAccountId()
        {
            return _usernames;
        }

        public IList<Rank> GetAllRanks()
        {
            return new List<Rank>();
        }

        public IList<PlayerStatistics> GetStatsOfPlayers(IList<int> playerAccountIds)
        {
            return _stats.Where(stats => playerAccountIds.Contains(stats.PlayerAccountId)).ToList();
        }

        public IDictionary<int, string> GetUsernamesOfPlayers(IList<int> playerAccountIds)
        {
            return _usernames;
        }

        public IDictionary<int, int> GetPublicTagsOfPlayers(IList<int> playerAccountIds)
        {
            return _publicTags.Where(tag => playerAccountIds.Contains(tag.Key)).ToDictionary(tag => tag.Key, tag => tag.Value);
        }
    }
}
