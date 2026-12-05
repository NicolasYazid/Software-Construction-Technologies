using GinRummy.Application.Ports.DirectDuel;
using GinRummy.Application.UseCases.DirectDuel;

namespace GinRummy.Server.Tests.Application.DirectDuel
{
    public class FakeChallengeRecorder : IChallengeRecorder
    {
        public void RecordSent(PendingChallenge challenge)
        {
        }

        public void RecordCancelled(PendingChallenge challenge)
        {
        }

        public void RecordDeclined(PendingChallenge challenge)
        {
        }

        public void RecordExpired(PendingChallenge challenge)
        {
        }

        public void RecordAccepted(PendingChallenge challenge)
        {
        }
    }
}
