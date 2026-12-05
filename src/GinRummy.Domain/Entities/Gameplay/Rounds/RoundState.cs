namespace GinRummy.Domain.Entities.Gameplay.Rounds
{
    public enum RoundState
    {
        FirstCardOfferToNonDealer,
        FirstCardOfferToDealer,
        Draw,
        Discard,
        DefenderLayDown,
        Finished
    }
}
