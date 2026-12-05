using System.Collections.Generic;
using System.Linq;

using GinRummy.Application.UseCases.PlayerCareer;
using GinRummy.Domain.Entities.PlayerCareer.Leaderboards;
using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.PlayerCareer
{
    [TestFixture]
    public class ViewLeaderboardUseCaseTests
    {
        private const int FirstPlayerId = 1;
        private const int SecondPlayerId = 2;
        private const int FirstPublicTag = 100001;
        private const int SecondPublicTag = 100002;
        private const string FirstUsername = "Ana";
        private const string SecondUsername = "Beto";

        private ViewLeaderboardUseCase _useCase;

        [SetUp]
        public void SetUp()
        {
            PlayerStatistics firstPlayerStatistics = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondPlayerStatistics = new PlayerStatistics(SecondPlayerId);
            secondPlayerStatistics.RecordWin();
            List<PlayerStatistics> allPlayerStatistics = new List<PlayerStatistics> { firstPlayerStatistics, secondPlayerStatistics };
            Dictionary<int, string> usernames = new Dictionary<int, string>
            {
                { FirstPlayerId, FirstUsername },
                { SecondPlayerId, SecondUsername }
            };
            Dictionary<int, int> publicTags = new Dictionary<int, int>
            {
                { FirstPlayerId, FirstPublicTag },
                { SecondPlayerId, SecondPublicTag }
            };
            FakeRankingRepository rankingRepository = new FakeRankingRepository(allPlayerStatistics, usernames, publicTags);
            _useCase = new ViewLeaderboardUseCase(rankingRepository, new RankResolver(), () => null);
        }

        [Test]
        public void Test_GetLeaderboard_GlobalLeaderboard_GivesEachPlayerItsOwnPublicTag()
        {
            Dictionary<int, int> expectedTags = new Dictionary<int, int>
            {
                { FirstPlayerId, FirstPublicTag },
                { SecondPlayerId, SecondPublicTag }
            };

            IReadOnlyList<LeaderboardPlayerPosition> leaderboard = _useCase.GetLeaderboard(FirstPlayerId, LeaderboardKind.Global);

            CollectionAssert.AreEquivalent(
                expectedTags,
                leaderboard.ToDictionary(position => position.PlayerStatistics.PlayerAccountId, position => position.PublicTag));
        }

        [Test]
        public void Test_GetLeaderboard_PlayerWithMoreWins_PutsItsPublicTagInFirstPlace()
        {
            IReadOnlyList<LeaderboardPlayerPosition> leaderboard = _useCase.GetLeaderboard(FirstPlayerId, LeaderboardKind.Global);

            Assert.AreEqual(SecondPublicTag, leaderboard[0].PublicTag);
        }
    }
}
