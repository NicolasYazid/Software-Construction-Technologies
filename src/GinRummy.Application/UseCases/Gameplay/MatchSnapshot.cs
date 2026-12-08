using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Domain.Entities.Gameplay;

namespace GinRummy.Application.UseCases.Gameplay
{
    public class MatchSnapshot
    {
        public MatchSnapshot(DuelPlayer dealer, DuelPlayer nonDealer, Match match)
        {
            Dealer = dealer;
            NonDealer = nonDealer;
            Match = match;
        }

        public DuelPlayer Dealer { get; private set; }
        public DuelPlayer NonDealer { get; private set; }
        public Match Match { get; private set; }
    }
}
