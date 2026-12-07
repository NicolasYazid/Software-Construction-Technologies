using System;

namespace GinRummy.Domain.Entities.Gameplay.MatchHistories
{
    public class MatchOutcome
    {
        private const int MinimumScore = 0;

        public MatchOutcome(bool hasWon, int scoreEarned, DateTime playedAt)
        {
            ValidateScore(scoreEarned);

            HasWon = hasWon;
            ScoreEarned = scoreEarned;
            PlayedAt = playedAt;
        }

        public bool HasWon { get; private set; }
        public int ScoreEarned { get; private set; }
        public DateTime PlayedAt { get; private set; }

        private static void ValidateScore(int scoreEarned)
        {
            if (scoreEarned < MinimumScore)
            {
                throw new ArgumentOutOfRangeException(nameof(scoreEarned), "The score earned in the match cannot be negative.");
            }
        }
    }
}
