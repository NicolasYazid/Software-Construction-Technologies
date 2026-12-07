using System;

namespace GinRummy.Domain.Entities.PlayerModeration.Sanctions
{
    public class SanctionSchedule
    {
        private SanctionSchedule(DateTime sanctionCreatedAt, DateTime startsAt)
        {
            CreatedAt = sanctionCreatedAt;
            StartsAt = startsAt;
            EndsAt = startsAt.Add(SanctionRules.SanctionDuration);
        }

        public DateTime CreatedAt { get; private set; }
        public DateTime StartsAt { get; private set; }
        public DateTime EndsAt { get; private set; }

        public static SanctionSchedule ScheduleAfter(DateTime sanctionCreatedAt, Sanction latestSanction)
        {
            DateTime startsAt = sanctionCreatedAt;
            bool isLatestSanctionPending = (latestSanction != null) && (latestSanction.EndsAt > sanctionCreatedAt) ? true : false;
            if (isLatestSanctionPending)
            {
                startsAt = latestSanction.EndsAt;
            }

            return new SanctionSchedule(sanctionCreatedAt, startsAt);
        }
    }
}
