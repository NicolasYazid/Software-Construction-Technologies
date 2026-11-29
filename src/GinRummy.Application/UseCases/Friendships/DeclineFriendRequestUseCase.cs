using System;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Friendships
{
    public class DeclineFriendRequestUseCase : IDeclineFriendRequestUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly IFriendshipAnnouncer _friendshipAnnouncer;
        private readonly FriendRequestTimeLimits _friendRequestTimeLimits;

        public DeclineFriendRequestUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            IFriendshipAnnouncer friendshipAnnouncer,
            FriendRequestTimeLimits friendRequestTimeLimits)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _friendshipAnnouncer = friendshipAnnouncer ?? throw new ArgumentNullException(nameof(friendshipAnnouncer));
            _friendRequestTimeLimits = friendRequestTimeLimits ?? throw new ArgumentNullException(nameof(friendRequestTimeLimits));
        }

        public RespondFriendRequestResult DeclineFriendRequest(int addresseeId, int friendRequestId)
        {
            RespondFriendRequestResult respondFriendRequestResult = RespondFriendRequestResult.RequestNotFound;
            int requesterId = 0;
            PlayerProfile addresseeProfile;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                addresseeProfile = FindAddresseeProfile(unitOfWork, addresseeId);
                FriendRequest request = unitOfWork.FriendshipRepository.FindRequestById(friendRequestId);
                if ((request != null) && (request.AddresseePlayerAccountId == addresseeId))
                {
                    requesterId = request.RequesterPlayerAccountId;
                    unitOfWork.FriendshipRepository.RemoveRequest(friendRequestId);
                    unitOfWork.Commit();
                    respondFriendRequestResult = RespondFriendRequestResult.Declined;
                }
            }

            if (respondFriendRequestResult == RespondFriendRequestResult.Declined)
            {
                _friendRequestTimeLimits.RegisterRejectionOrRemoval(requesterId, addresseeId);
                _friendshipAnnouncer.AnnounceFriendRequestDeclined(requesterId, addresseeProfile);
            }

            return respondFriendRequestResult;
        }

        private static PlayerProfile FindAddresseeProfile(IUnitOfWork unitOfWork, int addresseeId)
        {
            PlayerProfile addresseeProfile = unitOfWork.PlayerAccountRepository.FindProfileByPlayerAccountId(addresseeId);
            if (addresseeProfile == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a registered player.");
            }

            return addresseeProfile;
        }
    }
}
