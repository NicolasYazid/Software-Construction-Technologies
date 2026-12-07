using System;
using System.Globalization;

namespace GinRummy.Domain.Entities.Accounts.AccessTokens
{
    public sealed class AccessTokenOwner : IEquatable<AccessTokenOwner>
    {
        private const int HashMultiplier = 397;

        private AccessTokenOwner(int? playerAccountId, int? guestSessionId)
        {
            PlayerAccountId = playerAccountId;
            GuestSessionId = guestSessionId;
        }

        public int? PlayerAccountId { get; private set; }

        public int? GuestSessionId { get; private set; }

        public bool IsGuest
        {
            get { return GuestSessionId.HasValue; }
        }

        public static AccessTokenOwner OfPlayerAccount(int playerAccountId)
        {
            ValidatePlayerAccountId(playerAccountId);

            return new AccessTokenOwner(playerAccountId, null);
        }

        public static AccessTokenOwner OfGuestSession(int guestSessionId)
        {
            ValidateGuestSessionId(guestSessionId);

            return new AccessTokenOwner(null, guestSessionId);
        }

        public bool Equals(AccessTokenOwner other)
        {
            bool isSameAccount = (other != null) && (PlayerAccountId == other.PlayerAccountId) ? true : false;
            bool isSameOwner = isSameAccount && (GuestSessionId == other.GuestSessionId) ? true : false;

            return isSameOwner;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as AccessTokenOwner);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (PlayerAccountId.GetValueOrDefault() * HashMultiplier) ^ GuestSessionId.GetValueOrDefault();
            }
        }

        public override string ToString()
        {
            string kind = IsGuest ? "GuestSession" : "PlayerAccount";
            int identifier = IsGuest ? GuestSessionId.Value : PlayerAccountId.Value;

            return string.Format(CultureInfo.InvariantCulture, "{0} {1}", kind, identifier);
        }

        private static void ValidatePlayerAccountId(int playerAccountId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account that owns the access token must be positive.");
            }
        }

        private static void ValidateGuestSessionId(int guestSessionId)
        {
            if (guestSessionId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(guestSessionId),
                    "The ID of the guest session that owns the access token must be positive.");
            }
        }
    }
}
