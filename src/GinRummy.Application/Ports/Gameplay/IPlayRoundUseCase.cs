using GinRummy.Domain.Entities.Gameplay.Cards;

namespace GinRummy.Application.Ports.Gameplay
{
    public interface IPlayRoundUseCase
    {
        bool TakeFirstCard(int playerId);

        bool PassFirstCard(int playerId);

        bool DrawFromStock(int playerId);

        bool DrawFromDiscardPile(int playerId);

        bool Discard(int playerId, Card card);

        bool Knock(int playerId, Card discardedCard);

        void ForfeitRound(int playerId);

        void WaitForReconnection(int playerId);

        bool Rejoin(int playerId);
    }
}
