using GinRummy.Domain.Entities.Accounts.AccessTokens;

namespace GinRummy.Application.UseCases.DirectDuel
{
    // The registry of matches, the rounds and the lists of callbacks key every player by one number.
    // Accounts and guest sessions are numbered apart, so a guest takes the negative of its session and never collides with an account.
    public class DuelPlayer
    {
        public DuelPlayer(int playerAccountId, string name, int publicTag)
        {
            Id = playerAccountId;
            Name = name;
            PublicTag = publicTag;
        }

        private DuelPlayer(int guestSessionId, string name)
        {
            Id = -guestSessionId;
            Name = name;
            GuestSessionId = guestSessionId;
        }

        public int Id { get; private set; }

        public string Name { get; private set; }

        public int? PublicTag { get; private set; }

        public int? GuestSessionId { get; private set; }

        public bool IsGuest
        {
            get { return GuestSessionId.HasValue; }
        }

        public static DuelPlayer ForGuest(int guestSessionId, string name)
        {
            return new DuelPlayer(guestSessionId, name);
        }

        public static int ToPlayerId(AccessTokenOwner owner)
        {
            return ToPlayerId(owner.PlayerAccountId, owner.GuestSessionId);
        }

        public static int ToPlayerId(int? playerAccountId, int? guestSessionId)
        {
            return guestSessionId.HasValue ? -guestSessionId.Value : playerAccountId.Value;
        }

        public static bool IsGuestId(int playerId)
        {
            return playerId < 0 ? true : false;
        }

        public bool IsCalled(int? publicTag, int? guestSessionId)
        {
            return (PublicTag == publicTag) && (GuestSessionId == guestSessionId) ? true : false;
        }
    }
}
