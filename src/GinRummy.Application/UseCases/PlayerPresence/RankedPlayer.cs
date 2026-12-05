using System;

using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.PlayerCareer.Ranks;

namespace GinRummy.Application.UseCases.PlayerPresence
{
    public class RankedPlayer
    {
        public RankedPlayer(PlayerAccount playerAccount, int score, Rank rank)
        {
            if (playerAccount == null)
            {
                throw new ArgumentNullException(nameof(playerAccount));
            }

            AccessTokenOwner = AccessTokenOwner.OfPlayerAccount(playerAccount.PlayerAccountId);
            DisplayName = playerAccount.Username;
            PublicTag = playerAccount.PublicTag;
            Score = score;
            Rank = rank;
        }

        public RankedPlayer(GuestSession guest)
        {
            if (guest == null)
            {
                throw new ArgumentNullException(nameof(guest));
            }

            AccessTokenOwner = AccessTokenOwner.OfGuestSession(guest.GuestSessionId);
            DisplayName = guest.TemporalDisplayName;
        }

        public AccessTokenOwner AccessTokenOwner { get; private set; }

        public string DisplayName { get; private set; }

        public int? PublicTag { get; private set; }

        public bool IsGuest
        {
            get { return AccessTokenOwner.IsGuest; }
        }

        public int Score { get; private set; }

        public Rank Rank { get; private set; }
    }
}
