namespace GinRummy.Domain.Entities.Friendship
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
