using System;
using System.Collections.Generic;

using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Ports.Friendships;

namespace GinRummy.Server.Tests.Domain.Friendships
{
    public class FakeFriendshipRepository : IFriendshipRepository
    {
        private readonly List<FriendRequest> _requests;
        private readonly List<Friendship> _friendships;

        public FakeFriendshipRepository()
        {
            _requests = new List<FriendRequest>();
            _friendships = new List<Friendship>();
        }

        public FriendRequest FindRequest(int requesterPlayerAccountId, int addresseePlayerAccountId)
        {
            FriendRequest foundRequest = null;
            foreach (FriendRequest request in _requests)
            {
                bool isMatch = (request.RequesterPlayerAccountId == requesterPlayerAccountId)
                    && (request.AddresseePlayerAccountId == addresseePlayerAccountId)
                    ? true
                    : false;
                if (isMatch)
                {
                    foundRequest = request;
                }
            }

            return foundRequest;
        }

        public FriendRequest FindRequestById(int friendRequestId)
        {
            FriendRequest foundRequest = null;
            foreach (FriendRequest request in _requests)
            {
                if (request.FriendRequestId == friendRequestId)
                {
                    foundRequest = request;
                }
            }

            return foundRequest;
        }

        public IList<FriendRequest> GetRequestsReceivedBy(int addresseePlayerAccountId)
        {
            List<FriendRequest> receivedRequests = new List<FriendRequest>();
            foreach (FriendRequest request in _requests)
            {
                if (request.AddresseePlayerAccountId == addresseePlayerAccountId)
                {
                    receivedRequests.Add(request);
                }
            }

            return receivedRequests;
        }

        public int CountRequestsReceivedBy(int addresseePlayerAccountId)
        {
            return GetRequestsReceivedBy(addresseePlayerAccountId).Count;
        }

        public void AddRequest(FriendRequest newRequest)
        {
            if (newRequest == null)
            {
                throw new ArgumentNullException(nameof(newRequest));
            }

            _requests.Add(newRequest);
        }

        public void RemoveRequest(int friendRequestId)
        {
            FriendRequest request = FindRequestById(friendRequestId);
            if (request != null)
            {
                _requests.Remove(request);
            }
        }

        public Friendship FindFriendship(int firstPlayerAccountId, int secondPlayerAccountId)
        {
            int lowerPlayerAccountId = Math.Min(firstPlayerAccountId, secondPlayerAccountId);
            int higherPlayerAccountId = Math.Max(firstPlayerAccountId, secondPlayerAccountId);
            Friendship foundFriendship = null;
            foreach (Friendship friendship in _friendships)
            {
                bool isMatch = (friendship.LowerPlayerAccountId == lowerPlayerAccountId)
                    && (friendship.HigherPlayerAccountId == higherPlayerAccountId)
                    ? true
                    : false;
                if (isMatch)
                {
                    foundFriendship = friendship;
                }
            }

            return foundFriendship;
        }

        public IList<Friendship> GetFriendshipsOf(int playerAccountId)
        {
            List<Friendship> playerFriendships = new List<Friendship>();
            foreach (Friendship friendship in _friendships)
            {
                bool isPartOfFriendship = (friendship.LowerPlayerAccountId == playerAccountId)
                    || (friendship.HigherPlayerAccountId == playerAccountId)
                    ? true
                    : false;
                if (isPartOfFriendship)
                {
                    playerFriendships.Add(friendship);
                }
            }

            return playerFriendships;
        }

        public int CountFriendshipsOf(int playerAccountId)
        {
            return GetFriendshipsOf(playerAccountId).Count;
        }

        public void AddFriendship(Friendship newFriendship)
        {
            if (newFriendship == null)
            {
                throw new ArgumentNullException(nameof(newFriendship));
            }

            _friendships.Add(newFriendship);
        }

        public void RemoveFriendship(int firstPlayerAccountId, int secondPlayerAccountId)
        {
            Friendship friendship = FindFriendship(firstPlayerAccountId, secondPlayerAccountId);
            if (friendship != null)
            {
                _friendships.Remove(friendship);
            }
        }
    }
}
