using GinRummy.Domain.Entities.PlayerCareer.Statistics;

using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.PlayerCareer
{
    [TestFixture]
    public class PlayerStatisticsTests
    {
        private const int PlayerAccountId = 1;
        private const int InitialScore = 1000;

        [Test]
        public void Test_RecordWin_NewPlayer_AddsThePointsOfAMatch()
        {
            PlayerStatistics playerStatistics = new PlayerStatistics(PlayerAccountId);

            playerStatistics.RecordWin();

            Assert.AreEqual(InitialScore + PlayerStatistics.PointsPerMatch, playerStatistics.Score);
        }

        [Test]
        public void Test_RecordLoss_NewPlayer_SubtractsThePointsOfAMatch()
        {
            PlayerStatistics playerStatistics = new PlayerStatistics(PlayerAccountId);

            playerStatistics.RecordLoss();

            Assert.AreEqual(InitialScore - PlayerStatistics.PointsPerMatch, playerStatistics.Score);
        }

        [Test]
        public void Test_RecordLoss_ScoreAboutToRunOut_LeavesTheScoreAtZero()
        {
            PlayerStatistics playerStatistics = new PlayerStatistics(PlayerAccountId);
            for (int lossCount = 0; lossCount < InitialScore / PlayerStatistics.PointsPerMatch; lossCount++)
            {
                playerStatistics.RecordLoss();
            }

            playerStatistics.RecordLoss();

            Assert.AreEqual(0, playerStatistics.Score);
        }
    }
}
