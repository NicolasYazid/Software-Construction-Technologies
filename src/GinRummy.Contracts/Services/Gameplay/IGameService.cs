using System.ServiceModel;

using GinRummy.Contracts.DataContracts.Gameplay;
using GinRummy.Contracts.Faults.Shared;

namespace GinRummy.Contracts.Services.Gameplay
{
    [ServiceContract(CallbackContract = typeof(IGameCallback), SessionMode = SessionMode.Required)]
    public interface IGameService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void SubscribeToGame(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        bool RejoinGame(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        bool TakeFirstCard(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        bool PassFirstCard(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        bool DrawFromStock(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        bool DrawFromDiscardPile(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        bool Discard(string accessToken, PlayingCard card);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        bool Knock(string accessToken, PlayingCard discardedCard);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void ForfeitRound(string accessToken);

        [OperationContract(IsOneWay = true)]
        void UnsubscribeFromGame();
    }
}
