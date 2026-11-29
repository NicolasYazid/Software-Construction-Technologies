namespace GinRummy.Domain.Entities.Gameplay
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
