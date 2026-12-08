using System;
using System.Collections.Generic;
using System.Linq;

namespace GinRummy.Domain.Entities.PlayerCareer.Ranks
{
    public class RankResolver
    {
        public Rank ResolveRank(int score, IList<Rank> ranks)
        {
            if (ranks == null)
            {
                throw new ArgumentNullException(nameof(ranks));
            }

            Rank matchingRank = ranks.FirstOrDefault(rank => rank.IsScoreInRange(score));

            return matchingRank;
        }
    }
}
