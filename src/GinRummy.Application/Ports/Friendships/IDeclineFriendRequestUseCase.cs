using GinRummy.Domain.Entities.Friendships;

namespace GinRummy.Application.Ports.Friendships
{
    public interface IDeclineFriendRequestUseCase
    {
        RespondFriendRequestResult DeclineFriendRequest(int addresseeId, int friendRequestId);
    }
}
