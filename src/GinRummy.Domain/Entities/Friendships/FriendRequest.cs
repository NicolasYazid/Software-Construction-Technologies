using System;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;

namespace GinRummy.Domain.Entities.Friendships
{
    public class FriendRequest
    {
        public FriendRequest(int requesterPlayerAccountId, int addresseePlayerAccountId, DateTime createdAt)
        {
            ValidatePlayerAccountIds(requesterPlayerAccountId, addresseePlayerAccountId);

            RequesterPlayerAccountId = requesterPlayerAccountId;
            AddresseePlayerAccountId = addresseePlayerAccountId;
            CreatedAt = createdAt;
        }

        private FriendRequest()
        {
        }

        public int FriendRequestId { get; private set; }
        public int RequesterPlayerAccountId { get; private set; }
        public int AddresseePlayerAccountId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public PlayerAccount Requester { get; private set; }

        private static void ValidatePlayerAccountIds(int requesterPlayerAccountId, int addresseePlayerAccountId)
        {
            if (requesterPlayerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(requesterPlayerAccountId),
                    "The ID of the player account sending the friend request must be positive.");
            }

            if (addresseePlayerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(addresseePlayerAccountId),
                    "The ID of the player account receiving the friend request must be positive.");
            }

            if (requesterPlayerAccountId == addresseePlayerAccountId)
            {
                throw new ArgumentException(
                    "The ID of the player account sending the friend request and the ID of the player account receiving it are the same. "
                    + "A player cannot send a friend request to themselves.", nameof(addresseePlayerAccountId));
            }
        }
    }
}
