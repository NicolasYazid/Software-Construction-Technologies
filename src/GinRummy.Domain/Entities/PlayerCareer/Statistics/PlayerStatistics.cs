using System;

namespace GinRummy.Domain.Entities.PlayerCareer.Statistics
{
    public class PlayerStatistics
    {
        public const int PointsPerMatch = 25;
        private const int InitialScore = 1000;
        private const int LowestScore = 0;

        public PlayerStatistics(int playerAccountId)
        {
            ValidatePlayerAccountId(playerAccountId);

            PlayerAccountId = playerAccountId;
            Wins = 0;
            Losses = 0;
            Score = InitialScore;
        }

        protected PlayerStatistics()
        {
        }

        public int PlayerAccountId { get; private set; }

        public int Wins { get; private set; }

        public int Losses { get; private set; }

        public int Score { get; private set; }

        public int MatchesPlayed { get; private set; }

        public double WinRate
        {
            get
            {
                double winRate = 0d;
                if (MatchesPlayed > 0)
                {
                    winRate = (double)Wins / MatchesPlayed;
                }

                return winRate;
            }
        }

        public void RecordWin()
        {
            Wins++;
            Score += PointsPerMatch;
        }

        public void RecordLoss()
        {
            Losses++;
            Score = Math.Max(LowestScore, Score - PointsPerMatch);
        }

        private static void ValidatePlayerAccountId(int playerAccountId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account that owns the statistics must be positive.");
            }
        }
    }
}
