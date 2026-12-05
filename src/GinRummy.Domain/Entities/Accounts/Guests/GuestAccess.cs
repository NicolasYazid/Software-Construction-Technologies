using System;

using GinRummy.Domain.Entities.Accounts.AccessTokens;

namespace GinRummy.Domain.Entities.Accounts.Guests
{
    public class GuestAccess
    {
        public GuestAccess(GuestSession guest, AccessToken accessToken)
        {
            Guest = guest ?? throw new ArgumentNullException(nameof(guest));
            AccessToken = accessToken ?? throw new ArgumentNullException(nameof(accessToken));
        }

        public GuestSession Guest { get; private set; }

        public AccessToken AccessToken { get; private set; }
    }
}
