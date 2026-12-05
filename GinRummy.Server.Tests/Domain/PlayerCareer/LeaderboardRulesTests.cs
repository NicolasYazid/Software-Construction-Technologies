using System;
using System.Collections.Generic;

using GinRummy.Domain.Entities.PlayerCareer.Leaderboards;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerCareer
{
    [TestFixture]
    public class LeaderboardRulesTests
    {
        private const int FirstPlayerId = 1;
        private const int SecondPlayerId = 2;
        private const string FirstUsername = "Ana";
        private const string SecondUsername = "Beto";
        private const int LossesToEmptyNewScore = 40;
        private const int LossesToEmptyScoreAfterOneWin = 41;
        private const int LossesToEmptyScoreAfterTwoWins = 42;
        private const int SecondPlayerWins = 2;

        private IDictionary<int, string> _usernames;

        [SetUp]
        public void SetUp()
        {
            _usernames = new Dictionary<int, string>
            {
                { FirstPlayerId, FirstUsername },
                { SecondPlayerId, SecondUsername }
            };
        }

        [Test]
        public void Test_OrderByLeaderboardRules_SecondPlayerHasMoreWins_PutsSecondPlayerFirst()
        {
            PlayerStatistics firstPlayerStatistics = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondPlayerStatistics = new PlayerStatistics(SecondPlayerId);
            RecordWins(firstPlayerStatistics, 1);
            RecordLosses(firstPlayerStatistics, LossesToEmptyScoreAfterOneWin);
            RecordWins(secondPlayerStatistics, SecondPlayerWins);
            RecordLosses(secondPlayerStatistics, LossesToEmptyScoreAfterTwoWins);
            List<PlayerStatistics> allPlayerStatistics = new List<PlayerStatistics> { firstPlayerStatistics, secondPlayerStatistics };

            IList<PlayerStatistics> orderedPlayerStatistics = LeaderboardRules.OrderByLeaderboardRules(allPlayerStatistics, _usernames);

            Assert.AreEqual(SecondPlayerId, orderedPlayerStatistics[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_SameWinsAndSecondPlayerHasMoreScore_PutsSecondPlayerFirst()
        {
            PlayerStatistics firstPlayerStatistics = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondPlayerStatistics = new PlayerStatistics(SecondPlayerId);
            RecordWins(firstPlayerStatistics, 1);
            RecordLosses(firstPlayerStatistics, LossesToEmptyScoreAfterOneWin);
            RecordLosses(secondPlayerStatistics, LossesToEmptyScoreAfterOneWin);
            RecordWins(secondPlayerStatistics, 1);
            List<PlayerStatistics> allPlayerStatistics = new List<PlayerStatistics> { firstPlayerStatistics, secondPlayerStatistics };

            IList<PlayerStatistics> orderedPlayerStatistics = LeaderboardRules.OrderByLeaderboardRules(allPlayerStatistics, _usernames);

            Assert.AreEqual(SecondPlayerId, orderedPlayerStatistics[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_SameWinsAndScoreAndSecondPlayerHasFewerLosses_PutsSecondPlayerFirst()
        {
            PlayerStatistics firstPlayerStatistics = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondPlayerStatistics = new PlayerStatistics(SecondPlayerId);
            RecordLosses(firstPlayerStatistics, LossesToEmptyScoreAfterOneWin);
            RecordLosses(secondPlayerStatistics, LossesToEmptyNewScore);
            List<PlayerStatistics> allPlayerStatistics = new List<PlayerStatistics> { firstPlayerStatistics, secondPlayerStatistics };

            IList<PlayerStatistics> orderedPlayerStatistics = LeaderboardRules.OrderByLeaderboardRules(allPlayerStatistics, _usernames);

            Assert.AreEqual(SecondPlayerId, orderedPlayerStatistics[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_SameStatisticsAndFirstUsernameComesFirst_PutsFirstPlayerFirst()
        {
            PlayerStatistics firstPlayerStatistics = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondPlayerStatistics = new PlayerStatistics(SecondPlayerId);
            List<PlayerStatistics> allPlayerStatistics = new List<PlayerStatistics> { secondPlayerStatistics, firstPlayerStatistics };

            IList<PlayerStatistics> orderedPlayerStatistics = LeaderboardRules.OrderByLeaderboardRules(allPlayerStatistics, _usernames);

            Assert.AreEqual(FirstPlayerId, orderedPlayerStatistics[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_NullStatistics_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => LeaderboardRules.OrderByLeaderboardRules(null, _usernames));
        }

        [Test]
        public void Test_OrderByLeaderboardRules_NullUsernames_ThrowsArgumentNullException()
        {
            List<PlayerStatistics> allPlayerStatistics = new List<PlayerStatistics>
            {
                new PlayerStatistics(FirstPlayerId)
            };

            Assert.Throws<ArgumentNullException>(() => LeaderboardRules.OrderByLeaderboardRules(allPlayerStatistics, null));
        }

        private static void RecordWins(PlayerStatistics playerStatistics, int winCount)
        {
            for (int recordedWins = 0; recordedWins < winCount; recordedWins++)
            {
                playerStatistics.RecordWin();
            }
        }

        private static void RecordLosses(PlayerStatistics playerStatistics, int lossCount)
        {
            for (int recordedLosses = 0; recordedLosses < lossCount; recordedLosses++)
            {
                playerStatistics.RecordLoss();
            }
        }
    }
}
