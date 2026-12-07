using System;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;

namespace GinRummy.Domain.Entities.Gameplay.MatchHistories
{
    public class MatchHistory
    {
        private const int MinimumScore = 0;

        public MatchHistory(int playerAccountId, int opponentId, MatchOutcome outcome)
        {
            if (outcome == null)
            {
                throw new ArgumentNullException(nameof(outcome));
            }

            ValidatePlayerAccountIds(playerAccountId, opponentId);
            ValidateScore(outcome.ScoreEarned);

            PlayerAccountId = playerAccountId;
            OpponentId = opponentId;
            HasWon = outcome.HasWon;
            ScoreEarned = outcome.ScoreEarned;
            PlayedAt = outcome.PlayedAt;
        }

        protected MatchHistory()
        {
        }

        public int MatchId { get; private set; }

        public int PlayerAccountId { get; private set; }

        public int OpponentId { get; private set; }

        public bool HasWon { get; private set; }

        public int ScoreEarned { get; private set; }

        public DateTime PlayedAt { get; private set; }

        public virtual PlayerAccount PlayerAccount { get; private set; }

        public virtual PlayerAccount Opponent { get; private set; }

        private static void ValidatePlayerAccountIds(int playerAccountId, int opponentId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account that owns the match history must be positive.");
            }

            if (opponentId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(opponentId),
                    "The ID of the opponent's player account in the match history must be positive.");
            }

            if (playerAccountId == opponentId)
            {
                throw new ArgumentException(
                    "The ID of the player account that owns the match history and the ID of the opponent's player account are the same. "
                    + "A player cannot be their own opponent.", nameof(opponentId));
            }
        }

        private static void ValidateScore(int scoreEarned)
        {
            if (scoreEarned < MinimumScore)
            {
                throw new ArgumentOutOfRangeException(nameof(scoreEarned), "The score cannot be negative.");
            }
        }
    }
}
