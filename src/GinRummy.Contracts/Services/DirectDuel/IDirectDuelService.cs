using System.ServiceModel;

using GinRummy.Contracts.DataContracts.DirectDuel;
using GinRummy.Contracts.Faults.Shared;

namespace GinRummy.Contracts.Services.DirectDuel
{
    // A rival is named by its public tag when it has an account and by its guest session when it is a guest.
    [ServiceContract(CallbackContract = typeof(IDirectDuelCallback), SessionMode = SessionMode.Required)]
    public interface IDirectDuelService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void SubscribeToDirectDuel(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        ChallengeOutcome ChallengePlayer(string accessToken, int? challengedPublicTag, int? challengedGuestSessionId);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void CancelChallenge(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        ChallengeOutcome AcceptChallenge(string accessToken, int? challengerPublicTag, int? challengerGuestSessionId);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        ChallengeOutcome DeclineChallenge(string accessToken, int? challengerPublicTag, int? challengerGuestSessionId);

        [OperationContract(IsOneWay = true)]
        void UnsubscribeFromDirectDuel();
    }
}
