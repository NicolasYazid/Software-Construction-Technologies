using System;
using System.ServiceModel;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Contracts.DataContracts.Friendship;
using GinRummy.Contracts.Services.Friendship;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Services.Mappers.Friendships;

namespace GinRummy.Services.Services.Friendships
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class FriendRequestResponseService : IFriendRequestResponseService
    {
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly IAcceptFriendRequestUseCase _acceptFriendRequestUseCase;
        private readonly IDeclineFriendRequestUseCase _declineFriendRequestUseCase;

        public FriendRequestResponseService(
            AccountAccessPolicy accessPolicy,
            IAcceptFriendRequestUseCase acceptFriendRequestUseCase,
            IDeclineFriendRequestUseCase declineFriendRequestUseCase)
        {
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _acceptFriendRequestUseCase = acceptFriendRequestUseCase ?? throw new ArgumentNullException(nameof(acceptFriendRequestUseCase));
            _declineFriendRequestUseCase = declineFriendRequestUseCase
                ?? throw new ArgumentNullException(nameof(declineFriendRequestUseCase));
        }

        public FriendRequestResponseOutcome AcceptFriendRequest(string accessToken, int friendRequestId)
        {
            int addresseeId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            RespondFriendRequestResult respondFriendRequestResult = _acceptFriendRequestUseCase.AcceptFriendRequest(
                addresseeId,
                friendRequestId);

            return FriendshipMapper.MapToFriendRequestResponseOutcome(respondFriendRequestResult);
        }

        public FriendRequestResponseOutcome DeclineFriendRequest(string accessToken, int friendRequestId)
        {
            int addresseeId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            RespondFriendRequestResult respondFriendRequestResult = _declineFriendRequestUseCase.DeclineFriendRequest(
                addresseeId,
                friendRequestId);

            return FriendshipMapper.MapToFriendRequestResponseOutcome(respondFriendRequestResult);
        }
    }
}
