using System.Collections.Generic;

using GinRummy.Domain.Entities.Friendships;

namespace GinRummy.Application.Ports.Friendships
{
    public interface IViewPendingFriendRequestsUseCase
    {
        IList<FriendRequest> GetPendingFriendRequests(int addresseeId);
    }
}
