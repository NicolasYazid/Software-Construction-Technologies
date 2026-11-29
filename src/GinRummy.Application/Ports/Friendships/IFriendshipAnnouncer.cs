using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Entities.PlayerCustomization;

namespace GinRummy.Application.Ports.Friendships
{
    public interface IFriendshipAnnouncer
    {
        void AnnounceFriendRequestReceived(FriendRequest newRequest, PlayerProfile requesterProfile);

        void AnnounceFriendshipCreated(PlayerProfile requesterProfile, PlayerProfile addresseeProfile);

        void AnnounceFriendRequestDeclined(int requesterId, PlayerProfile declinerProfile);

        void AnnounceFriendRemoved(PlayerProfile removerProfile, PlayerProfile removedFriendProfile);
    }
}
