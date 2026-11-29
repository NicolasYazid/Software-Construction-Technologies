using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface ILogInPort
    {
        LogInSummary LogIn(string email, string password);

        GuestAccess LogInAsGuest();
    }
}
