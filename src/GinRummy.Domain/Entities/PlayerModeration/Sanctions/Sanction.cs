using System;

using GinRummy.Domain.Entities.SocialCommunication;

namespace GinRummy.Domain.Entities.PlayerModeration.Sanctions
{
    public class Sanction
    {
        public const int ReasonKeyMaxLength = 100;
        public const int MessageKeyMaxLength = 100;

        public Sanction(Warning warning, MessageChannel origin, SanctionSchedule sanctionSchedule)
        {
            if (warning == null)
            {
                throw new ArgumentNullException(nameof(warning));
            }

            if (sanctionSchedule == null)
            {
                throw new ArgumentNullException(nameof(sanctionSchedule));
            }

            PlayerAccountId = warning.PlayerAccountId;
            WarningId = warning.WarningId;
            ReasonKey = SanctionRules.SanctionReasonKey;
            MessageKey = SanctionRules.FindSanctionMessageKey(origin);
            CreatedAt = sanctionSchedule.CreatedAt;
            StartsAt = sanctionSchedule.StartsAt;
            EndsAt = sanctionSchedule.EndsAt;
        }

        protected Sanction()
        {
        }

        public int SanctionId { get; private set; }
        public int PlayerAccountId { get; private set; }
        public int WarningId { get; private set; }
        public string ReasonKey { get; private set; }
        public string MessageKey { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime StartsAt { get; private set; }
        public DateTime EndsAt { get; private set; }

        public bool IsActiveAt(DateTime moment)
        {
            return (StartsAt <= moment) && (EndsAt > moment) ? true : false;
        }
    }
}
