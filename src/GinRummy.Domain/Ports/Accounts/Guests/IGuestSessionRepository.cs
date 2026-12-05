using GinRummy.Domain.Entities.Accounts.Guests;

namespace GinRummy.Domain.Ports.Accounts.Guests
{
    public interface IGuestSessionRepository
    {
        GuestSession FindById(int guestSessionId);

        void Add(GuestSession newGuest);
    }
}
