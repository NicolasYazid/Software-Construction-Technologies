using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.LogIn;

namespace GinRummy.Application.Ports.Authentication
{
    public interface ILogInUseCase
    {
        LogInSummary LogIn(string email, string password);

        GuestAccess LogInAsGuest();
    }
}
