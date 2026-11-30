using System;

namespace GinRummy.Domain.Entities.PlayerModeration
{
    public class Sanction
    {
        public const int ReasonKeyMaxLength = 100;
        public const int MessageKeyMaxLength = 100;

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
