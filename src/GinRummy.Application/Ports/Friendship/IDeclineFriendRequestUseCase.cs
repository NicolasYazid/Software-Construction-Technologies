using GinRummy.Domain.Entities.Friendship;

namespace GinRummy.Application.Ports.Friendship
{
    public interface IDeclineFriendRequestUseCase
    {
        RespondFriendRequestResult DeclineFriendRequest(int addresseeId, int friendRequestId);
    }
}
