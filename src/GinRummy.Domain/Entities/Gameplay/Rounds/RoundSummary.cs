namespace GinRummy.Domain.Entities.Gameplay.Rounds
{
    public sealed class RoundSummary
    {
        public RoundSummary(int? winnerId, int points, RoundResult roundResult)
        {
            WinnerId = winnerId;
            Points = points;
            RoundResult = roundResult;
        }

        public int? WinnerId { get; private set; }
        public int Points { get; private set; }
        public RoundResult RoundResult { get; private set; }
    }
}
