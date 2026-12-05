using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Friendships;

namespace GinRummy.Application.Ports.Friendships
{
    public interface IFriendshipAnnouncer
    {
        void AnnounceFriendRequestReceived(FriendRequest newRequest, PlayerAccount requesterPlayerAccount);

        void AnnounceFriendshipCreated(PlayerAccount requesterPlayerAccount, PlayerAccount addresseePlayerAccount);

        void AnnounceFriendRequestDeclined(int requesterId, PlayerAccount declinerPlayerAccount);

        void AnnounceFriendRemoved(PlayerAccount removerPlayerAccount, PlayerAccount removedFriendPlayerAccount);
    }
}
