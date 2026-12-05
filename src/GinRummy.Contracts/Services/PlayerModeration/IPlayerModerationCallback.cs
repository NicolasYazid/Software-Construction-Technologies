using System.ServiceModel;

using GinRummy.Contracts.DataContracts.PlayerModeration;

namespace GinRummy.Contracts.Services.PlayerModeration
{
    public interface IPlayerModerationCallback
    {
        [OperationContract(IsOneWay = true)]
        void OnPlayerModerationEvent(PlayerModerationEvent playerModerationEvent);
    }
}
