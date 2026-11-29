using GinRummy.Domain.Entities.DirectDuel;

namespace GinRummy.Application.Ports.DirectDuel
{
    public interface IChallengeUseCase
    {
        ChallengePlayerResult Challenge(int challengerId, int? challengedPublicTag, int? challengedGuestSessionId);

        void Cancel(int challengerId);

        ChallengePlayerResult Accept(int challengedId, int? challengerPublicTag, int? challengerGuestSessionId);

        ChallengePlayerResult Decline(int challengedId, int? challengerPublicTag, int? challengerGuestSessionId);
    }
}
