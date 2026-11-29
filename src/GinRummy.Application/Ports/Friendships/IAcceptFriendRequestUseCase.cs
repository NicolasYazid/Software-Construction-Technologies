using GinRummy.Domain.Entities.Friendships;

namespace GinRummy.Application.Ports.Friendships
{
    public interface IAcceptFriendRequestUseCase
    {
        RespondFriendRequestResult AcceptFriendRequest(int addresseeId, int friendRequestId);
    }
}
