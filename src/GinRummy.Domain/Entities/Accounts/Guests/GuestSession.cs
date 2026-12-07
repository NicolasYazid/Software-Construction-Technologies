using System;

namespace GinRummy.Domain.Entities.Accounts.Guests
{
    public class GuestSession
    {
        public const int TemporalDisplayNameMaxLength = 20;

        public GuestSession(string temporalDisplayName, DateTime createdAt)
        {
            ValidateDisplayName(temporalDisplayName);

            TemporalDisplayName = temporalDisplayName.Trim();
            CreatedAt = createdAt;
        }

        private GuestSession()
        {
        }

        public int GuestSessionId { get; private set; }
        public string TemporalDisplayName { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private static void ValidateDisplayName(string temporalDisplayName)
        {
            if (string.IsNullOrWhiteSpace(temporalDisplayName))
            {
                throw new ArgumentException("The display name of the guest session is required.", nameof(temporalDisplayName));
            }

            if (temporalDisplayName.Trim().Length > TemporalDisplayNameMaxLength)
            {
                throw new ArgumentException("The display name of the guest session is too long.", nameof(temporalDisplayName));
            }
        }
    }
}
