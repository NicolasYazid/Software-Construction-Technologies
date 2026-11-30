using System;
using System.ServiceModel;

using GinRummy.Contracts.Faults.Shared;

namespace GinRummy.Contracts.Services.PlayerModeration
{
    [ServiceContract]
    public interface IPlayerModerationService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void ReportMessage(string accessToken, Guid messageId);
    }
}
