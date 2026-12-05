using GinRummy.Domain.Entities.Accounts.Emails;

namespace GinRummy.Domain.Ports.Accounts.Emails
{
    public interface IEmailSender
    {
        SendEmailResult Send(string destinationAddress, string subject, string body);
    }
}
