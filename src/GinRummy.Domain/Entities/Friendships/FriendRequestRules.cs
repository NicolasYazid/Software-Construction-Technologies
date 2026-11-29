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

        public static SendFriendRequestResult CheckNewRequest(IFriendRepository friendRepository, int senderId, int addresseeId)
        {
            if (friendRepository == null)
            {
                throw new ArgumentNullException(nameof(friendRepository));
            }

            SendFriendRequestResult sendFriendRequestResult = SendFriendRequestResult.Sent;
            if (senderId == addresseeId)
            {
                sendFriendRequestResult = SendFriendRequestResult.SelfRequest;
            }
            else if (friendRepository.FindFriendship(senderId, addresseeId) != null)
            {
                sendFriendRequestResult = SendFriendRequestResult.AlreadyFriends;
            }
            else if (friendRepository.FindRequest(senderId, addresseeId) != null)
            {
                sendFriendRequestResult = SendFriendRequestResult.RequestAlreadySent;
            }
            else if (friendRepository.FindRequest(addresseeId, senderId) != null)
            {
                sendFriendRequestResult = SendFriendRequestResult.IncomingRequestExists;
            }
            else if (friendRepository.CountFriendshipsOf(senderId) >= MaxFriendsPerPlayer)
            {
                sendFriendRequestResult = SendFriendRequestResult.SenderFriendLimitReached;
            }
            else if (friendRepository.CountFriendshipsOf(addresseeId) >= MaxFriendsPerPlayer)
            {
                sendFriendRequestResult = SendFriendRequestResult.AddresseeFriendLimitReached;
            }
            else if (friendRepository.CountRequestsReceivedBy(addresseeId) >= MaxPendingRequestsPerPlayer)
            {
                sendFriendRequestResult = SendFriendRequestResult.AddresseeHasTooManyRequests;
            }

            return sendFriendRequestResult;
        }

        public static RespondFriendRequestResult CheckAcceptance(IFriendRepository friendRepository, int requesterId, int addresseeId)
        {
            if (friendRepository == null)
            {
                throw new ArgumentNullException(nameof(friendRepository));
            }

            RespondFriendRequestResult respondFriendRequestResult = RespondFriendRequestResult.Accepted;
            bool hasFriendship = friendRepository.FindFriendship(requesterId, addresseeId) != null ? true : false;
            if (!hasFriendship && (friendRepository.CountFriendshipsOf(requesterId) >= MaxFriendsPerPlayer))
            {
                respondFriendRequestResult = RespondFriendRequestResult.RequesterFriendLimitReached;
            }
            else if (!hasFriendship && (friendRepository.CountFriendshipsOf(addresseeId) >= MaxFriendsPerPlayer))
            {
                respondFriendRequestResult = RespondFriendRequestResult.AddresseeFriendLimitReached;
            }

            return respondFriendRequestResult;
        }
    }
}
