using System.ServiceModel;

namespace GinRummy.Contracts.Services.DirectDuel
{
    public interface IDirectDuelCallback
    {
        [OperationContract(IsOneWay = true)]
        void OnChallengeReceived(string challengerName, int? challengerPublicTag, int? challengerGuestSessionId);

        [OperationContract(IsOneWay = true)]
        void OnChallengeCancelled(int? challengerPublicTag, int? challengerGuestSessionId);

        [OperationContract(IsOneWay = true)]
        void OnChallengeDeclined(int? challengedPublicTag, int? challengedGuestSessionId);
    }
}
