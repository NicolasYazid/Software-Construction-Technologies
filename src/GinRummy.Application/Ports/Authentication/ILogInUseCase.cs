using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface ILogInUseCase
    {
        LogInSummary LogIn(string email, string password);

        GuestAccess LogInAsGuest();
    }
}
