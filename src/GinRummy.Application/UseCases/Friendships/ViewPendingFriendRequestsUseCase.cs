using System;
using System.Collections.Generic;

using GinRummy.Application.Ports.Friendships;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Friendships
{
    public class ViewPendingFriendRequestsUseCase : IViewPendingFriendRequestsUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;

        public ViewPendingFriendRequestsUseCase(Func<IUnitOfWork> unitOfWorkFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
        }

        public IList<FriendRequest> GetPendingFriendRequests(int addresseeId)
        {
            IList<FriendRequest> pendingRequests;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                pendingRequests = unitOfWork.FriendshipRepository.GetRequestsReceivedBy(addresseeId);
            }

            return pendingRequests;
        }
    }
}
