using System;
using System.Collections.Generic;

using GinRummy.Contracts.DataContracts.Friendship;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Friendships;
using ContractFriendRequest = GinRummy.Contracts.DataContracts.Friendship.FriendRequest;
using DomainFriendRequest = GinRummy.Domain.Entities.Friendships.FriendRequest;

namespace GinRummy.Services.Mappers.Friendships
{
    public static class FriendshipMapper
    {
        public static ContractFriendRequest MapToFriendRequest(DomainFriendRequest newRequest, PlayerAccount requesterPlayerAccount)
        {
            if (newRequest == null)
            {
                throw new ArgumentNullException(nameof(newRequest));
            }

            if (requesterPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(requesterPlayerAccount));
            }

            return new ContractFriendRequest
            {
                FriendRequestId = newRequest.FriendRequestId,
                RequesterUsername = requesterPlayerAccount.Username,
                RequesterPublicTag = requesterPlayerAccount.PublicTag,
                SentAt = newRequest.CreatedAt
            };
        }

        public static List<ContractFriendRequest> MapToFriendRequests(IList<DomainFriendRequest> pendingRequests)
        {
            if (pendingRequests == null)
            {
                throw new ArgumentNullException(nameof(pendingRequests));
            }

            List<ContractFriendRequest> mappedRequests = new List<ContractFriendRequest>();
            foreach (DomainFriendRequest pendingRequest in pendingRequests)
            {
                mappedRequests.Add(MapToFriendRequest(pendingRequest, pendingRequest.Requester));
            }

            return mappedRequests;
        }

        public static FriendshipEvent MapToReceivedFriendshipEvent(DomainFriendRequest newRequest, PlayerAccount requesterPlayerAccount)
        {
            if (newRequest == null)
            {
                throw new ArgumentNullException(nameof(newRequest));
            }

            if (requesterPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(requesterPlayerAccount));
            }

            return new FriendshipEvent
            {
                EventType = FriendshipEventType.FriendRequestReceived,
                OtherPlayerPublicTag = requesterPlayerAccount.PublicTag,
                FriendRequestId = newRequest.FriendRequestId,
                OtherPlayerUsername = requesterPlayerAccount.Username,
                SentAt = newRequest.CreatedAt
            };
        }

        public static FriendshipEvent MapToFriendshipEvent(FriendshipEventType eventType, PlayerAccount otherPlayerAccount)
        {
            if (otherPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(otherPlayerAccount));
            }

            return new FriendshipEvent
            {
                EventType = eventType,
                OtherPlayerPublicTag = otherPlayerAccount.PublicTag
            };
        }

        public static FriendRequestOutcome MapToFriendRequestOutcome(SendFriendRequestResult sendFriendRequestResult)
        {
            return (FriendRequestOutcome)Enum.Parse(typeof(FriendRequestOutcome), sendFriendRequestResult.ToString());
        }

        public static FriendRequestResponseOutcome MapToFriendRequestResponseOutcome(RespondFriendRequestResult respondFriendRequestResult)
        {
            return (FriendRequestResponseOutcome)Enum.Parse(typeof(FriendRequestResponseOutcome), respondFriendRequestResult.ToString());
        }
    }
}
