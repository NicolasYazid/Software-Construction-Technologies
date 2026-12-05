using GinRummy.Domain.Entities.Accounts.Credentials;

namespace GinRummy.Domain.Ports.Accounts.Credentials
{
    public interface IPasswordHasher
    {
        string HashPassword(Password password);
        bool VerifyPassword(string plainTextPassword, string hash);
    }
}
