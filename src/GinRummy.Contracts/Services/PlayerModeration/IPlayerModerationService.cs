using System;
using System.ServiceModel;

using GinRummy.Contracts.Faults.Shared;

namespace GinRummy.Contracts.Services.PlayerModeration
{
    [ServiceContract(CallbackContract = typeof(IPlayerModerationCallback), SessionMode = SessionMode.Required)]
    public interface IPlayerModerationService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void SubscribeToPlayerModeration(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void ReportMessage(string accessToken, Guid messageId);

        [OperationContract(IsOneWay = true)]
        void UnsubscribeFromPlayerModeration();
    }
}
