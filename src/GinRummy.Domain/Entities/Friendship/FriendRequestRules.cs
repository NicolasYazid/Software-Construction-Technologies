using System;

using GinRummy.Domain.Ports.Friendship;

namespace GinRummy.Domain.Entities.Friendship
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
            else if (friendRepository.FindFriendShip(senderId, addresseeId) != null)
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
            else if (friendRepository.CountFriendShipsOf(senderId) >= MaxFriendsPerPlayer)
            {
                sendFriendRequestResult = SendFriendRequestResult.SenderFriendLimitReached;
            }
            else if (friendRepository.CountFriendShipsOf(addresseeId) >= MaxFriendsPerPlayer)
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
            bool hasFriendship = friendRepository.FindFriendShip(requesterId, addresseeId) != null ? true : false;
            if (!hasFriendship && (friendRepository.CountFriendShipsOf(requesterId) >= MaxFriendsPerPlayer))
            {
                respondFriendRequestResult = RespondFriendRequestResult.RequesterFriendLimitReached;
            }
            else if (!hasFriendship && (friendRepository.CountFriendShipsOf(addresseeId) >= MaxFriendsPerPlayer))
            {
                respondFriendRequestResult = RespondFriendRequestResult.AddresseeFriendLimitReached;
            }

            return respondFriendRequestResult;
        }
    }
}
