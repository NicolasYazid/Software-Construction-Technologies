using System;

using GinRummy.Domain.Ports.Friendships;

namespace GinRummy.Domain.Entities.Friendships
{
    public static class FriendRequestRules
    {
        public const int MaxFriendsPerPlayer = 30;
        public const int MaxPendingRequestsPerPlayer = 30;
        public const int MaxRequestsPerPeriod = 6;
        public static readonly TimeSpan RequestCountingPeriod = TimeSpan.FromMinutes(1);
        public static readonly TimeSpan WaitingTimeAfterRejectionOrRemoval = TimeSpan.FromMinutes(2);

        public static SendFriendRequestResult CheckNewRequest(IFriendshipRepository friendshipRepository, int senderId, int addresseeId)
        {
            if (friendshipRepository == null)
            {
                throw new ArgumentNullException(nameof(friendshipRepository));
            }

            SendFriendRequestResult sendFriendRequestResult = SendFriendRequestResult.Sent;
            if (senderId == addresseeId)
            {
                sendFriendRequestResult = SendFriendRequestResult.SelfRequest;
            }
            else if (friendshipRepository.FindFriendship(senderId, addresseeId) != null)
            {
                sendFriendRequestResult = SendFriendRequestResult.AlreadyFriends;
            }
            else if (friendshipRepository.FindRequest(senderId, addresseeId) != null)
            {
                sendFriendRequestResult = SendFriendRequestResult.RequestAlreadySent;
            }
            else if (friendshipRepository.FindRequest(addresseeId, senderId) != null)
            {
                sendFriendRequestResult = SendFriendRequestResult.IncomingRequestExists;
            }
            else if (friendshipRepository.CountFriendshipsOf(senderId) >= MaxFriendsPerPlayer)
            {
                sendFriendRequestResult = SendFriendRequestResult.SenderFriendLimitReached;
            }
            else if (friendshipRepository.CountFriendshipsOf(addresseeId) >= MaxFriendsPerPlayer)
            {
                sendFriendRequestResult = SendFriendRequestResult.AddresseeFriendLimitReached;
            }
            else if (friendshipRepository.CountRequestsReceivedBy(addresseeId) >= MaxPendingRequestsPerPlayer)
            {
                sendFriendRequestResult = SendFriendRequestResult.AddresseeHasTooManyRequests;
            }

            return sendFriendRequestResult;
        }

        public static RespondFriendRequestResult CheckAcceptance(
            IFriendshipRepository friendshipRepository,
            int requesterId,
            int addresseeId)
        {
            if (friendshipRepository == null)
            {
                throw new ArgumentNullException(nameof(friendshipRepository));
            }

            RespondFriendRequestResult respondFriendRequestResult = RespondFriendRequestResult.Accepted;
            bool hasFriendship = friendshipRepository.FindFriendship(requesterId, addresseeId) != null ? true : false;
            if (!hasFriendship && (friendshipRepository.CountFriendshipsOf(requesterId) >= MaxFriendsPerPlayer))
            {
                respondFriendRequestResult = RespondFriendRequestResult.RequesterFriendLimitReached;
            }
            else if (!hasFriendship && (friendshipRepository.CountFriendshipsOf(addresseeId) >= MaxFriendsPerPlayer))
            {
                respondFriendRequestResult = RespondFriendRequestResult.AddresseeFriendLimitReached;
            }

            return respondFriendRequestResult;
        }

        public static bool CanRespond(FriendRequest friendRequest, int respondingPlayerAccountId)
        {
            if (friendRequest == null)
            {
                throw new ArgumentNullException(nameof(friendRequest));
            }

            return friendRequest.AddresseePlayerAccountId == respondingPlayerAccountId ? true : false;
        }

        public static bool IsRequestClosedBy(RespondFriendRequestResult respondFriendRequestResult)
        {
            return respondFriendRequestResult != RespondFriendRequestResult.AddresseeFriendLimitReached ? true : false;
        }

        public static bool CanCreateFriendship(RespondFriendRequestResult respondFriendRequestResult, Friendship existingFriendship)
        {
            return (respondFriendRequestResult == RespondFriendRequestResult.Accepted) && (existingFriendship == null) ? true : false;
        }
    }
}
