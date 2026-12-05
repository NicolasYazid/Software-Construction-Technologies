using System;

namespace GinRummy.Domain.Entities.PlayerModeration.Sanctions
{
    public class SanctionSchedule
    {
        private SanctionSchedule(DateTime createdAt, DateTime startsAt)
        {
            CreatedAt = createdAt;
            StartsAt = startsAt;
            EndsAt = startsAt.Add(SanctionRules.SanctionDuration);
        }

        public DateTime CreatedAt { get; private set; }
        public DateTime StartsAt { get; private set; }
        public DateTime EndsAt { get; private set; }

        public static SanctionSchedule ScheduleAfter(DateTime createdAt, Sanction latestSanction)
        {
            DateTime startsAt = createdAt;
            bool isLatestSanctionPending = (latestSanction != null) && (latestSanction.EndsAt > createdAt) ? true : false;
            if (isLatestSanctionPending)
            {
                startsAt = latestSanction.EndsAt;
            }

            return new SanctionSchedule(createdAt, startsAt);
        }
    }
}
