using System;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;

namespace GinRummy.Domain.Entities.Friendships
{
    public class Friendship
    {
        public Friendship(int firstPlayerAccountId, int secondPlayerAccountId)
        {
            ValidatePlayerAccountIds(firstPlayerAccountId, secondPlayerAccountId);

            LowerPlayerAccountId = Math.Min(firstPlayerAccountId, secondPlayerAccountId);
            HigherPlayerAccountId = Math.Max(firstPlayerAccountId, secondPlayerAccountId);
        }

        protected Friendship()
        {
        }

        public int FriendshipId { get; private set; }
        public int LowerPlayerAccountId { get; private set; }
        public int HigherPlayerAccountId { get; private set; }
        public virtual PlayerAccount LowerPlayerAccount { get; private set; }
        public virtual PlayerAccount HigherPlayerAccount { get; private set; }

        public int GetFriendIdOf(int playerAccountId)
        {
            if ((playerAccountId != LowerPlayerAccountId) && (playerAccountId != HigherPlayerAccountId))
            {
                throw new ArgumentException("The player is not part of this friendship.", nameof(playerAccountId));
            }

            int friendId = LowerPlayerAccountId;
            if (playerAccountId == LowerPlayerAccountId)
            {
                friendId = HigherPlayerAccountId;
            }

            return friendId;
        }

        private static void ValidatePlayerAccountIds(int firstPlayerAccountId, int secondPlayerAccountId)
        {
            if (firstPlayerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(firstPlayerAccountId),
                    "The ID of the first player account of the friendship must be positive.");
            }

            if (secondPlayerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(secondPlayerAccountId),
                    "The ID of the second player account of the friendship must be positive.");
            }

            if (firstPlayerAccountId == secondPlayerAccountId)
            {
                throw new ArgumentException("A player cannot be a friend of themselves.", nameof(secondPlayerAccountId));
            }
        }
    }
}
