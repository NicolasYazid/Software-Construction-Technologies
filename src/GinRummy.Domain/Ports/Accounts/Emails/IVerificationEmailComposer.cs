using GinRummy.Domain.Entities.Accounts.VerificationCodes;

namespace GinRummy.Domain.Ports.Accounts.Emails
{
    public interface IVerificationEmailComposer
    {
        string ComposeSubject(VerificationPurpose purpose, string localeCode);

        string ComposeBody(VerificationPurpose purpose, string plainCode, string localeCode);
    }
}
