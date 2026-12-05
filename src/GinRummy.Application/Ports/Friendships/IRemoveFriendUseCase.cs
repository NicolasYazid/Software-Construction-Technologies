namespace GinRummy.Application.Ports.Friendships
{
    public interface IRemoveFriendUseCase
    {
        void RemoveFriend(int playerId, int friendPublicTag);
    }
}
