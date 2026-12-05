namespace GinRummy.Domain.Entities.DirectDuel
{
    public enum ChallengePlayerResult
    {
        Done,
        PlayerNotAvailable,
        PlayerNotFound,
        AlreadyChallenging,
        OpponentBusy,
        AccountSuspended,
        ChallengeExpired,
        CannotChallengeSelf,
        ConcurrentChallenge
    }
}