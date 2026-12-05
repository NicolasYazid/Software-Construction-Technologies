using GinRummy.Domain.Entities.PlayerCareer.Statistics;

using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerCareer
{
    [TestFixture]
    public class PlayerStatsTests
    {
        private const int PlayerAccountId = 1;
        private const int InitialScore = 1000;

        [Test]
        public void Test_RecordWin_NewPlayer_AddsThePointsOfAMatch()
        {
            PlayerStatistics stats = new PlayerStatistics(PlayerAccountId);

            stats.RecordWin();

            Assert.AreEqual(InitialScore + PlayerStatistics.PointsPerMatch, stats.Score);
        }

        [Test]
        public void Test_RecordLoss_NewPlayer_SubtractsThePointsOfAMatch()
        {
            PlayerStatistics stats = new PlayerStatistics(PlayerAccountId);

            stats.RecordLoss();

            Assert.AreEqual(InitialScore - PlayerStatistics.PointsPerMatch, stats.Score);
        }

        [Test]
        public void Test_RecordLoss_ScoreAboutToRunOut_LeavesTheScoreAtZero()
        {
            PlayerStatistics stats = new PlayerStatistics(PlayerAccountId);
            for (int lossCount = 0; lossCount < InitialScore / PlayerStatistics.PointsPerMatch; lossCount++)
            {
                stats.RecordLoss();
            }

            stats.RecordLoss();

            Assert.AreEqual(0, stats.Score);
        }
    }
}
