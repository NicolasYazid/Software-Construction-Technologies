using GinRummy.Domain.Entities.Friendship;

namespace GinRummy.Application.Ports.Friendship
{
    public interface IAcceptFriendRequestUseCase
    {
        RespondFriendRequestResult AcceptFriendRequest(int addresseeId, int friendRequestId);
    }
}
