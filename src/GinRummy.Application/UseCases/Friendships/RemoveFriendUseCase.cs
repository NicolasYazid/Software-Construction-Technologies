using System;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Domain;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Friendships
{
    public class RemoveFriendUseCase : IRemoveFriendUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly IFriendshipAnnouncer _friendshipAnnouncer;
        private readonly FriendRequestTimeLimits _friendRequestTimeLimits;

        public RemoveFriendUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            IFriendshipAnnouncer friendshipAnnouncer,
            FriendRequestTimeLimits friendRequestTimeLimits)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _friendshipAnnouncer = friendshipAnnouncer ?? throw new ArgumentNullException(nameof(friendshipAnnouncer));
            _friendRequestTimeLimits = friendRequestTimeLimits ?? throw new ArgumentNullException(nameof(friendRequestTimeLimits));
        }

        public void RemoveFriend(int playerId, int friendPublicTag)
        {
            bool isFriendshipRemoved = false;
            PlayerProfile playerProfile;
            PlayerProfile friendProfile;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                playerProfile = FindPlayerProfile(unitOfWork, playerId);
                friendProfile = unitOfWork.PlayerAccountRepository.FindByPublicTag(friendPublicTag);
                if (friendProfile != null)
                {
                    isFriendshipRemoved = RemoveExistingFriendship(unitOfWork, playerId, friendProfile.PlayerAccountId);
                }
            }

            if (isFriendshipRemoved)
            {
                _friendRequestTimeLimits.RegisterRejectionOrRemoval(friendProfile.PlayerAccountId, playerId);
                _friendshipAnnouncer.AnnounceFriendRemoved(playerProfile, friendProfile);
            }
        }

        private static bool RemoveExistingFriendship(IUnitOfWork unitOfWork, int playerId, int friendId)
        {
            bool isFriendshipRemoved = false;
            if (unitOfWork.FriendshipRepository.FindFriendship(playerId, friendId) != null)
            {
                unitOfWork.FriendshipRepository.RemoveFriendship(playerId, friendId);
                unitOfWork.Commit();
                isFriendshipRemoved = true;
            }

            return isFriendshipRemoved;
        }

        private static PlayerProfile FindPlayerProfile(IUnitOfWork unitOfWork, int playerId)
        {
            PlayerProfile playerProfile = unitOfWork.PlayerAccountRepository.FindProfileByPlayerAccountId(playerId);
            if (playerProfile == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a registered player.");
            }

            return playerProfile;
        }
    }
}
