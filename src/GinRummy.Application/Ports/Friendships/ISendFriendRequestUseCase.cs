using GinRummy.Domain.Entities.Friendships;

namespace GinRummy.Application.Ports.Friendships
{
    public interface ISendFriendRequestUseCase
    {
        SendFriendRequestResult SendFriendRequest(int senderId, int addresseePublicTag);
    }
}
