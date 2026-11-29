namespace GinRummy.Domain.Entities.Friendships
{
    public enum RespondFriendRequestResult
    {
        Accepted,
        Declined,
        RequestNotFound,
        RequesterFriendLimitReached,
        AddresseeFriendLimitReached
    }
}
