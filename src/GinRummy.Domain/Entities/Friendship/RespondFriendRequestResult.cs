namespace GinRummy.Domain.Entities.Friendship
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
