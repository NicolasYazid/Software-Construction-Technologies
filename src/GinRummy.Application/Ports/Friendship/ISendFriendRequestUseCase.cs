using GinRummy.Domain.Entities.Friendship;

namespace GinRummy.Application.Ports.Friendship
{
    public interface ISendFriendRequestUseCase
    {
        SendFriendRequestResult SendFriendRequest(int senderId, int addresseePublicTag);
    }
}
