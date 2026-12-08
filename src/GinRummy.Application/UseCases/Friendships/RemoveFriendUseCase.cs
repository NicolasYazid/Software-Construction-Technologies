using System;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Friendships;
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
            PlayerAccount playerAccount;
            PlayerAccount friendPlayerAccount;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                playerAccount = FindPlayerAccount(unitOfWork, playerId);
                friendPlayerAccount = unitOfWork.PlayerAccountRepository.FindByPublicTag(friendPublicTag);
                if (friendPlayerAccount != null)
                {
                    isFriendshipRemoved = RemoveExistingFriendship(unitOfWork, playerId, friendPlayerAccount.PlayerAccountId);
                }
            }

            if (isFriendshipRemoved)
            {
                _friendRequestTimeLimits.RegisterRejectionOrRemoval(friendPlayerAccount.PlayerAccountId, playerId);
                _friendshipAnnouncer.AnnounceFriendRemoved(playerAccount, friendPlayerAccount);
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

        private static PlayerAccount FindPlayerAccount(IUnitOfWork unitOfWork, int playerId)
        {
            PlayerAccount playerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerId);
            if (playerAccount == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a registered player.");
            }

            return playerAccount;
        }
    }
}
