using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Application.Ports.PlayerCareer;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Entities.PlayerCareer.Leaderboards;
using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using GinRummy.Domain.Ports.PlayerCareer;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.PlayerCareer
{
    public class ViewLeaderboardUseCase : IViewLeaderboardUseCase
    {
        private const int FirstPlace = 1;

        private readonly IRankingRepository _rankingRepository;
        private readonly RankResolver _rankResolver;
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;

        public ViewLeaderboardUseCase(IRankingRepository rankingRepository, RankResolver rankResolver, Func<IUnitOfWork> unitOfWorkFactory)
        {
            _rankingRepository = rankingRepository ?? throw new ArgumentNullException(nameof(rankingRepository));
            _rankResolver = rankResolver ?? throw new ArgumentNullException(nameof(rankResolver));
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
        }

        public IReadOnlyList<LeaderboardPlayerPosition> GetLeaderboard(int playerId, LeaderboardKind leaderboardKind)
        {
            IList<PlayerStatistics> allPlayerStatistics;
            IDictionary<int, string> usernames;
            if (leaderboardKind == LeaderboardKind.Friends)
            {
                IList<int> playerAccountIds = FindPlayerAndFriendIds(playerId);
                allPlayerStatistics = _rankingRepository.GetStatisticsOfPlayers(playerAccountIds);
                usernames = _rankingRepository.GetUsernamesOfPlayers(playerAccountIds);
            }
            else
            {
                allPlayerStatistics = _rankingRepository.GetStatisticsRankedByScore();
                usernames = _rankingRepository.GetUsernamesByPlayerAccountId();
            }

            IList<Rank> ranks = _rankingRepository.GetAllRanks();
            IDictionary<int, int> publicTags = _rankingRepository.GetPublicTagsOfPlayers(
                allPlayerStatistics.Select(playerStatistics => playerStatistics.PlayerAccountId).ToList());
            IReadOnlyList<LeaderboardPlayerPosition> leaderboard = BuildLeaderboard(allPlayerStatistics, usernames, publicTags, ranks);

            return leaderboard;
        }

        private IList<int> FindPlayerAndFriendIds(int playerId)
        {
            List<int> playerAccountIds = new List<int>();
            playerAccountIds.Add(playerId);
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                foreach (Friendship friendship in unitOfWork.FriendshipRepository.GetFriendshipsOf(playerId))
                {
                    playerAccountIds.Add(friendship.GetFriendIdOf(playerId));
                }
            }

            return playerAccountIds;
        }

        private IReadOnlyList<LeaderboardPlayerPosition> BuildLeaderboard(
            IList<PlayerStatistics> allPlayerStatistics,
            IDictionary<int, string> usernames,
            IDictionary<int, int> publicTags,
            IList<Rank> ranks)
        {
            List<LeaderboardPlayerPosition> leaderboard = new List<LeaderboardPlayerPosition>();
            IList<PlayerStatistics> orderedPlayerStatistics = LeaderboardRules.OrderByLeaderboardRules(allPlayerStatistics, usernames);
            int place = FirstPlace;
            foreach (PlayerStatistics playerStatistics in orderedPlayerStatistics)
            {
                Rank rank = _rankResolver.ResolveRank(playerStatistics.Score, ranks);
                string username = usernames[playerStatistics.PlayerAccountId];
                int publicTag = publicTags[playerStatistics.PlayerAccountId];
                leaderboard.Add(new LeaderboardPlayerPosition(place, publicTag, playerStatistics, new RankedUsername(username, rank)));
                place++;
            }

            return leaderboard;
        }
    }
}
