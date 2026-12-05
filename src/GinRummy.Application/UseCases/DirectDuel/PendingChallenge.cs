using System;

namespace GinRummy.Application.UseCases.DirectDuel
{
    public class PendingChallenge
    {
        public const int LifetimeMinutes = 1;

        public PendingChallenge(DuelPlayer challenger, DuelPlayer challenged, DateTime sentAt)
        {
            Challenger = challenger;
            Challenged = challenged;
            SentAt = sentAt;
        }

        public DuelPlayer Challenger { get; private set; }

        public DuelPlayer Challenged { get; private set; }

        public DateTime SentAt { get; private set; }

        public DateTime ExpiresAt
        {
            get { return SentAt.AddMinutes(LifetimeMinutes); }
        }

        public bool HasGuest
        {
            get { return Challenger.IsGuest || Challenged.IsGuest ? true : false; }
        }

        public bool IsExpiredAt(DateTime moment)
        {
            return moment >= ExpiresAt ? true : false;
        }
    }
}
