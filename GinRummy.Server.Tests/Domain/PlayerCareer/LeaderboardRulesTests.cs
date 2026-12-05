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
            PlayerStatistics firstStats = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondStats = new PlayerStatistics(SecondPlayerId);
            RecordWins(firstStats, 1);
            RecordLosses(firstStats, LossesToEmptyScoreAfterOneWin);
            RecordWins(secondStats, SecondPlayerWins);
            RecordLosses(secondStats, LossesToEmptyScoreAfterTwoWins);
            List<PlayerStatistics> stats = new List<PlayerStatistics> { firstStats, secondStats };

            IList<PlayerStatistics> orderedStats = LeaderboardRules.OrderByLeaderboardRules(stats, _usernames);

            Assert.AreEqual(SecondPlayerId, orderedStats[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_SameWinsAndSecondPlayerHasMoreScore_PutsSecondPlayerFirst()
        {
            PlayerStatistics firstStats = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondStats = new PlayerStatistics(SecondPlayerId);
            RecordWins(firstStats, 1);
            RecordLosses(firstStats, LossesToEmptyScoreAfterOneWin);
            RecordLosses(secondStats, LossesToEmptyScoreAfterOneWin);
            RecordWins(secondStats, 1);
            List<PlayerStatistics> stats = new List<PlayerStatistics> { firstStats, secondStats };

            IList<PlayerStatistics> orderedStats = LeaderboardRules.OrderByLeaderboardRules(stats, _usernames);

            Assert.AreEqual(SecondPlayerId, orderedStats[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_SameWinsAndScoreAndSecondPlayerHasFewerLosses_PutsSecondPlayerFirst()
        {
            PlayerStatistics firstStats = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondStats = new PlayerStatistics(SecondPlayerId);
            RecordLosses(firstStats, LossesToEmptyScoreAfterOneWin);
            RecordLosses(secondStats, LossesToEmptyNewScore);
            List<PlayerStatistics> stats = new List<PlayerStatistics> { firstStats, secondStats };

            IList<PlayerStatistics> orderedStats = LeaderboardRules.OrderByLeaderboardRules(stats, _usernames);

            Assert.AreEqual(SecondPlayerId, orderedStats[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_SameStatsAndFirstUsernameComesFirst_PutsFirstPlayerFirst()
        {
            PlayerStatistics firstStats = new PlayerStatistics(FirstPlayerId);
            PlayerStatistics secondStats = new PlayerStatistics(SecondPlayerId);
            List<PlayerStatistics> stats = new List<PlayerStatistics> { secondStats, firstStats };

            IList<PlayerStatistics> orderedStats = LeaderboardRules.OrderByLeaderboardRules(stats, _usernames);

            Assert.AreEqual(FirstPlayerId, orderedStats[0].PlayerAccountId);
        }

        [Test]
        public void Test_OrderByLeaderboardRules_NullStats_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => LeaderboardRules.OrderByLeaderboardRules(null, _usernames));
        }

        [Test]
        public void Test_OrderByLeaderboardRules_NullUsernames_ThrowsArgumentNullException()
        {
            List<PlayerStatistics> stats = new List<PlayerStatistics>
            {
                new PlayerStatistics(FirstPlayerId)
            };

            Assert.Throws<ArgumentNullException>(() => LeaderboardRules.OrderByLeaderboardRules(stats, null));
        }

        private static void RecordWins(PlayerStatistics stats, int winCount)
        {
            for (int recordedWins = 0; recordedWins < winCount; recordedWins++)
            {
                stats.RecordWin();
            }
        }

        private static void RecordLosses(PlayerStatistics stats, int lossCount)
        {
            for (int recordedLosses = 0; recordedLosses < lossCount; recordedLosses++)
            {
                stats.RecordLoss();
            }
        }
    }
}
