using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Ports.Friendships;
using GinRummy.Persistence.Persistence;

namespace GinRummy.Persistence.Repositories
{
    public class FriendshipRepository : IFriendshipRepository
    {
        private readonly GinRummyContext _context;

        public FriendshipRepository(GinRummyContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public FriendRequest FindRequest(int requesterPlayerAccountId, int addresseePlayerAccountId)
        {
            return _context.FriendRequests
                .Where(request => request.RequesterPlayerAccountId == requesterPlayerAccountId)
                .FirstOrDefault(request => request.AddresseePlayerAccountId == addresseePlayerAccountId);
        }

        public FriendRequest FindRequestById(int friendRequestId)
        {
            return _context.FriendRequests.FirstOrDefault(request => request.FriendRequestId == friendRequestId);
        }

        public IList<FriendRequest> GetRequestsReceivedBy(int addresseePlayerAccountId)
        {
            return _context.FriendRequests
                .Include(request => request.Requester.PlayerProfile)
                .Where(request => request.AddresseePlayerAccountId == addresseePlayerAccountId)
                .OrderBy(request => request.CreatedAt)
                .ToList();
        }

        public int CountRequestsReceivedBy(int addresseePlayerAccountId)
        {
            return _context.FriendRequests.Count(request => request.AddresseePlayerAccountId == addresseePlayerAccountId);
        }

        public void AddRequest(FriendRequest newRequest)
        {
            _context.FriendRequests.Add(newRequest);
            _context.SaveChanges();
        }

        public void RemoveRequest(int friendRequestId)
        {
            FriendRequest request = FindRequestById(friendRequestId);
            if (request != null)
            {
                _context.FriendRequests.Remove(request);
                _context.SaveChanges();
            }
        }

        public Friendship FindFriendship(int firstPlayerAccountId, int secondPlayerAccountId)
        {
            int lowerPlayerAccountId = Math.Min(firstPlayerAccountId, secondPlayerAccountId);
            int higherPlayerAccountId = Math.Max(firstPlayerAccountId, secondPlayerAccountId);

            return _context.Friendships
                .Where(friendship => friendship.LowerPlayerAccountId == lowerPlayerAccountId)
                .FirstOrDefault(friendship => friendship.HigherPlayerAccountId == higherPlayerAccountId);
        }

        public IList<Friendship> GetFriendshipsOf(int playerAccountId)
        {
            return _context.Friendships
                .Include(friendship => friendship.LowerPlayerAccount.PlayerProfile)
                .Include(friendship => friendship.HigherPlayerAccount.PlayerProfile)
                .Where(friendship => (friendship.LowerPlayerAccountId == playerAccountId)
                    || (friendship.HigherPlayerAccountId == playerAccountId))
                .ToList();
        }

        public int CountFriendshipsOf(int playerAccountId)
        {
            return _context.Friendships
                .Count(friendship => (friendship.LowerPlayerAccountId == playerAccountId)
                    || (friendship.HigherPlayerAccountId == playerAccountId));
        }

        public void AddFriendship(Friendship newFriendship)
        {
            _context.Friendships.Add(newFriendship);
            _context.SaveChanges();
        }

        public void RemoveFriendship(int firstPlayerAccountId, int secondPlayerAccountId)
        {
            Friendship friendship = FindFriendship(firstPlayerAccountId, secondPlayerAccountId);
            if (friendship != null)
            {
                _context.Friendships.Remove(friendship);
                _context.SaveChanges();
            }
        }
    }
}
