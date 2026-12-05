using System;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Ports.Friendships;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Friendships
{
    public class AcceptFriendRequestUseCase : IAcceptFriendRequestUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly IFriendshipAnnouncer _friendshipAnnouncer;

        public AcceptFriendRequestUseCase(Func<IUnitOfWork> unitOfWorkFactory, IFriendshipAnnouncer friendshipAnnouncer)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _friendshipAnnouncer = friendshipAnnouncer ?? throw new ArgumentNullException(nameof(friendshipAnnouncer));
        }

        public RespondFriendRequestResult AcceptFriendRequest(int addresseeId, int friendRequestId)
        {
            RespondFriendRequestResult respondFriendRequestResult = RespondFriendRequestResult.RequestNotFound;
            bool isFriendshipCreated = false;
            PlayerAccount requesterPlayerAccount = null;
            PlayerAccount addresseePlayerAccount;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                addresseePlayerAccount = FindAddresseePlayerAccount(unitOfWork, addresseeId);
                FriendRequest request = unitOfWork.FriendshipRepository.FindRequestById(friendRequestId);
                if ((request != null) && (request.AddresseePlayerAccountId == addresseeId))
                {
                    respondFriendRequestResult = FriendRequestRules.CheckAcceptance(
                        unitOfWork.FriendshipRepository,
                        request.RequesterPlayerAccountId,
                        addresseeId);
                    isFriendshipCreated = ApplyAcceptance(unitOfWork.FriendshipRepository, request, respondFriendRequestResult);
                    requesterPlayerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(request.RequesterPlayerAccountId);
                    unitOfWork.Commit();
                }
            }

            if (isFriendshipCreated && (requesterPlayerAccount != null))
            {
                _friendshipAnnouncer.AnnounceFriendshipCreated(requesterPlayerAccount, addresseePlayerAccount);
            }

            return respondFriendRequestResult;
        }

        private static bool ApplyAcceptance(
            IFriendshipRepository friendshipRepository,
            FriendRequest request,
            RespondFriendRequestResult respondFriendRequestResult)
        {
            bool isFriendshipCreated = false;
            int requesterId = request.RequesterPlayerAccountId;
            Friendship existingFriendship = friendshipRepository.FindFriendship(requesterId, request.AddresseePlayerAccountId);
            if (respondFriendRequestResult != RespondFriendRequestResult.AddresseeFriendLimitReached)
            {
                friendshipRepository.RemoveRequest(request.FriendRequestId);
            }

            if ((respondFriendRequestResult == RespondFriendRequestResult.Accepted) && (existingFriendship == null))
            {
                friendshipRepository.AddFriendship(new Friendship(requesterId, request.AddresseePlayerAccountId));
                isFriendshipCreated = true;
            }

            return isFriendshipCreated;
        }

        private static PlayerAccount FindAddresseePlayerAccount(IUnitOfWork unitOfWork, int addresseeId)
        {
            PlayerAccount addresseePlayerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(addresseeId);
            if (addresseePlayerAccount == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a registered player.");
            }

            return addresseePlayerAccount;
        }
    }
}
