using GinRummy.Application.UseCases.DirectDuel;

namespace GinRummy.Application.Ports.DirectDuel
{
    public interface IChallengeUseCase
    {
        ChallengeOutcome Challenge(int challengerId, int? challengedPublicTag, int? challengedGuestSessionId);

        void Cancel(int challengerId);

        ChallengeOutcome Accept(int challengedId, int? challengerPublicTag, int? challengerGuestSessionId);

        ChallengeOutcome Decline(int challengedId, int? challengerPublicTag, int? challengerGuestSessionId);
    }
}
