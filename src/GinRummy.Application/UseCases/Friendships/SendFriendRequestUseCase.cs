using System;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Ports.Friendships;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Friendships
{
    public class SendFriendRequestUseCase : ISendFriendRequestUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly IFriendshipAnnouncer _friendshipAnnouncer;
        private readonly FriendRequestTimeLimits _friendRequestTimeLimits;

        public SendFriendRequestUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            IFriendshipAnnouncer friendshipAnnouncer,
            FriendRequestTimeLimits friendRequestTimeLimits)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _friendshipAnnouncer = friendshipAnnouncer ?? throw new ArgumentNullException(nameof(friendshipAnnouncer));
            _friendRequestTimeLimits = friendRequestTimeLimits ?? throw new ArgumentNullException(nameof(friendRequestTimeLimits));
        }

        public SendFriendRequestResult SendFriendRequest(int senderId, int addresseePublicTag)
        {
            SendFriendRequestResult sendFriendRequestResult = SendFriendRequestResult.TooManyRequestsPerMinute;
            if (_friendRequestTimeLimits.CanSendAnotherRequest(senderId))
            {
                sendFriendRequestResult = StoreFriendRequest(senderId, addresseePublicTag);
            }

            return sendFriendRequestResult;
        }

        private SendFriendRequestResult StoreFriendRequest(int senderId, int addresseePublicTag)
        {
            SendFriendRequestResult sendFriendRequestResult = SendFriendRequestResult.PlayerNotFound;
            PlayerProfile senderProfile;
            FriendRequest newRequest = null;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                senderProfile = FindSenderProfile(unitOfWork, senderId);
                PlayerProfile addresseeProfile = unitOfWork.PlayerAccountRepository.FindByPublicTag(addresseePublicTag);
                if (addresseeProfile != null)
                {
                    sendFriendRequestResult = CheckRequestToAddressee(unitOfWork.FriendshipRepository, senderId,
                        addresseeProfile.PlayerAccountId);
                }

                if (sendFriendRequestResult == SendFriendRequestResult.Sent)
                {
                    DateTime sentAt = _friendRequestTimeLimits.RegisterSentRequest(senderId);
                    newRequest = new FriendRequest(senderId, addresseeProfile.PlayerAccountId, sentAt);
                    unitOfWork.FriendshipRepository.AddRequest(newRequest);
                    unitOfWork.Commit();
                }
            }

            if (sendFriendRequestResult == SendFriendRequestResult.Sent)
            {
                _friendshipAnnouncer.AnnounceFriendRequestReceived(newRequest, senderProfile);
            }

            return sendFriendRequestResult;
        }

        private SendFriendRequestResult CheckRequestToAddressee(IFriendshipRepository friendshipRepository, int senderId, int addresseeId)
        {
            SendFriendRequestResult sendFriendRequestResult = SendFriendRequestResult.WaitingTimeNotOver;
            if (_friendRequestTimeLimits.HasWaitingTimeEnded(senderId, addresseeId))
            {
                sendFriendRequestResult = FriendRequestRules.CheckNewRequest(friendshipRepository, senderId, addresseeId);
            }

            return sendFriendRequestResult;
        }

        private static PlayerProfile FindSenderProfile(IUnitOfWork unitOfWork, int senderId)
        {
            PlayerProfile senderProfile = unitOfWork.PlayerAccountRepository.FindProfileByPlayerAccountId(senderId);
            if (senderProfile == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a registered player.");
            }

            return senderProfile;
        }
    }
}
