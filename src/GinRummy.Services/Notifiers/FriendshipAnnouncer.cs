using System;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Contracts.DataContracts.Friendship;
using GinRummy.Contracts.Services.Friendship;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Services.Mappers.Friendships;
using DomainFriendRequest = GinRummy.Domain.Entities.Friendships.FriendRequest;

namespace GinRummy.Services.Notifiers
{
    public class FriendshipAnnouncer : IFriendshipAnnouncer
    {
        private readonly OnlinePlayers<IFriendshipCallback> _onlinePlayers;

        public FriendshipAnnouncer(OnlinePlayers<IFriendshipCallback> onlinePlayers)
        {
            _onlinePlayers = onlinePlayers ?? throw new ArgumentNullException(nameof(onlinePlayers));
        }

        public void AnnounceFriendRequestReceived(DomainFriendRequest newRequest, PlayerAccount requesterPlayerAccount)
        {
            if (newRequest == null)
            {
                throw new ArgumentNullException(nameof(newRequest));
            }

            if (requesterPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(requesterPlayerAccount));
            }

            FriendshipEvent eventForAddressee = FriendshipMapper.MapToReceivedFriendshipEvent(newRequest, requesterPlayerAccount);
            SendFriendshipEvent(newRequest.AddresseePlayerAccountId, eventForAddressee);
        }

        public void AnnounceFriendshipCreated(PlayerAccount requesterPlayerAccount, PlayerAccount addresseePlayerAccount)
        {
            if (requesterPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(requesterPlayerAccount));
            }

            if (addresseePlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(addresseePlayerAccount));
            }

            FriendshipEventType eventType = FriendshipEventType.FriendRequestAccepted;
            FriendshipEvent eventForRequester = FriendshipMapper.MapToFriendshipEvent(eventType, addresseePlayerAccount);
            FriendshipEvent eventForAddressee = FriendshipMapper.MapToFriendshipEvent(eventType, requesterPlayerAccount);
            SendFriendshipEvent(requesterPlayerAccount.PlayerAccountId, eventForRequester);
            SendFriendshipEvent(addresseePlayerAccount.PlayerAccountId, eventForAddressee);
        }

        public void AnnounceFriendRequestDeclined(int requesterId, PlayerAccount declinerPlayerAccount)
        {
            if (declinerPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(declinerPlayerAccount));
            }

            FriendshipEventType eventType = FriendshipEventType.FriendRequestDeclined;
            FriendshipEvent eventForRequester = FriendshipMapper.MapToFriendshipEvent(eventType, declinerPlayerAccount);
            SendFriendshipEvent(requesterId, eventForRequester);
        }

        public void AnnounceFriendRemoved(PlayerAccount removerPlayerAccount, PlayerAccount removedFriendPlayerAccount)
        {
            if (removerPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(removerPlayerAccount));
            }

            if (removedFriendPlayerAccount == null)
            {
                throw new ArgumentNullException(nameof(removedFriendPlayerAccount));
            }

            FriendshipEventType eventType = FriendshipEventType.FriendRemoved;
            FriendshipEvent eventForRemover = FriendshipMapper.MapToFriendshipEvent(eventType, removedFriendPlayerAccount);
            FriendshipEvent eventForRemovedFriend = FriendshipMapper.MapToFriendshipEvent(eventType, removerPlayerAccount);
            SendFriendshipEvent(removerPlayerAccount.PlayerAccountId, eventForRemover);
            SendFriendshipEvent(removedFriendPlayerAccount.PlayerAccountId, eventForRemovedFriend);
        }

        private void SendFriendshipEvent(int playerId, FriendshipEvent friendshipEvent)
        {
            WcfCallbackDispatcher<IFriendshipCallback> playerDispatcher = _onlinePlayers.FindDispatcherOfPlayer(playerId);
            if (playerDispatcher != null)
            {
                playerDispatcher.EnqueueNotice(callback => callback.OnFriendshipEvent(friendshipEvent));
            }
        }
    }
}
