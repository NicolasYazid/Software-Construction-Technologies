using System;

namespace GinRummy.Domain.Entities.PlayerCareer.Ranks
{
    public class Rank
    {
        public const int NameMaxLength = 1;

        private Rank()
        {
        }

        public int RankId { get; private set; }
        public string Name { get; private set; }
        public int MinimumScore { get; private set; }
        public int MaximumScore { get; private set; }

        public bool IsScoreInRange(int playerScore)
        {
            if (playerScore < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerScore),
                    "The score of the player account to compare with the rank must not be negative.");
            }

            bool isScoreInRange = (playerScore >= MinimumScore) && (playerScore <= MaximumScore) ? true : false;

            return isScoreInRange;
        }
    }
}
