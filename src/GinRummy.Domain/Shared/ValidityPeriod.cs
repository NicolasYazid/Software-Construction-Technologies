using System;

namespace GinRummy.Domain.Shared
{
    public class ValidityPeriod
    {
        public ValidityPeriod(DateTime createdAt, DateTime expiresAt)
        {
            ValidateExpiry(createdAt, expiresAt);

            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
        }

        public DateTime CreatedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }

        private static void ValidateExpiry(DateTime createdAt, DateTime expiresAt)
        {
            if (expiresAt <= createdAt)
            {
                throw new ArgumentOutOfRangeException(nameof(expiresAt),
                    "The expiry date of the validity period must be after its creation date.");
            }
        }
    }
}
