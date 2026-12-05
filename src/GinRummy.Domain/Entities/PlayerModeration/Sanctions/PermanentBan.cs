using System;

namespace GinRummy.Domain.Entities.PlayerModeration.Sanctions
{
    public class PermanentBan
    {
        public const int ReasonKeyMaxLength = 100;
        public const int MessageKeyMaxLength = 100;

        public PermanentBan(Sanction sanction, DateTime createdAt)
        {
            if (sanction == null)
            {
                throw new ArgumentNullException(nameof(sanction));
            }

            PlayerAccountId = sanction.PlayerAccountId;
            SanctionId = sanction.SanctionId;
            ReasonKey = SanctionRules.BanReasonKey;
            MessageKey = SanctionRules.BanMessageKey;
            CreatedAt = createdAt;
        }

        protected PermanentBan()
        {
        }

        public int PermanentBanId { get; private set; }
        public int PlayerAccountId { get; private set; }
        public int SanctionId { get; private set; }
        public string ReasonKey { get; private set; }
        public string MessageKey { get; private set; }
        public DateTime CreatedAt { get; private set; }
    }
}
