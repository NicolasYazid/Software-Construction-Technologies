using GinRummy.Domain.Entities.Gameplay;

namespace GinRummy.Application.UseCases.Gameplay
{
    // The database keeps no column for who deals or for the step of the round,
    // so they are saved in the deck state next to the stock they belong to.
    public class DeckRecord
    {
        public int DealerId { get; set; }
        public RoundState RoundState { get; set; }
        public bool IsDiscardPileClosed { get; set; }
        public int[] Stock { get; set; }
    }
}
