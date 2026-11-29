namespace GinRummy.Contracts.DataContracts.DirectDuel
{
    public enum ChallengeOutcome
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