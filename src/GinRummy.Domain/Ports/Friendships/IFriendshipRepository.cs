using System.Collections.Generic;

using GinRummy.Domain.Entities.Friendships;

namespace GinRummy.Domain.Ports.Friendships
{
    public interface IFriendshipRepository
    {
        FriendRequest FindRequest(int requesterPlayerAccountId, int addresseePlayerAccountId);

        FriendRequest FindRequestById(int friendRequestId);

        IList<FriendRequest> GetRequestsReceivedBy(int addresseePlayerAccountId);

        int CountRequestsReceivedBy(int addresseePlayerAccountId);

        void AddRequest(FriendRequest newRequest);

        void RemoveRequest(int friendRequestId);

        Friendship FindFriendship(int firstPlayerAccountId, int secondPlayerAccountId);

        IList<Friendship> GetFriendshipsOf(int playerAccountId);

        int CountFriendshipsOf(int playerAccountId);

        void AddFriendship(Friendship newFriendship);

        void RemoveFriendship(int firstPlayerAccountId, int secondPlayerAccountId);
    }
}
