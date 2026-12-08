using System.Collections.Generic;

namespace GinRummy.Domain.Entities.Gameplay
{
    // Both piles list their bottom card first, so a pile is rebuilt by placing its cards in the same order.
    public class RoundLayout
    {
        public int DealerId { get; set; }
        public int NonDealerId { get; set; }
        public int CurrentPlayerId { get; set; }
        public RoundState RoundState { get; set; }
        public bool IsDiscardPileClosed { get; set; }
        public IList<Card> DealerHand { get; set; }
        public IList<Card> NonDealerHand { get; set; }
        public IList<Card> Stock { get; set; }
        public IList<Card> DiscardPile { get; set; }
    }
}
