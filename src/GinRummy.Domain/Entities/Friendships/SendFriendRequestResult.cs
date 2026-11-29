namespace GinRummy.Domain.Entities.Friendships
{
    public enum SendFriendRequestResult
    {
        Sent,
        PlayerNotFound,
        SelfRequest,
        AlreadyFriends,
        RequestAlreadySent,
        IncomingRequestExists,
        AddresseeHasTooManyRequests,
        SenderFriendLimitReached,
        AddresseeFriendLimitReached,
        TooManyRequestsPerMinute,
        WaitingTimeNotOver
    }
}
