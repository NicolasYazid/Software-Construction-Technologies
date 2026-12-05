using System;

using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.PlayerPreferences;
using GinRummy.Domain.Ports.Accounts.Emails;
using GinRummy.Domain.Ports.PlayerPreferences;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.VerificationCodes
{
    public class VerificationCodeSender
    {
        private readonly VerificationCodeIssuer _codeIssuer;
        private readonly IEmailSender _emailSender;
        private readonly IVerificationEmailComposer _emailComposer;

        public VerificationCodeSender(
            VerificationCodeIssuer codeIssuer,
            IEmailSender emailSender,
            IVerificationEmailComposer emailComposer)
        {
            _codeIssuer = codeIssuer ?? throw new ArgumentNullException(nameof(codeIssuer));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _emailComposer = emailComposer ?? throw new ArgumentNullException(nameof(emailComposer));
        }

        public bool CanSend(IUnitOfWork unitOfWork, PlayerAccount account, VerificationPurpose purpose)
        {
            return _codeIssuer.CanIssue(unitOfWork.VerificationCodeRepository, account.PlayerAccountId, purpose);
        }

        public TimeSpan FindSendWait(IUnitOfWork unitOfWork, PlayerAccount account, VerificationPurpose purpose)
        {
            return _codeIssuer.FindIssueWait(unitOfWork.VerificationCodeRepository, account.PlayerAccountId, purpose);
        }

        public SendEmailResult Send(IUnitOfWork unitOfWork, PlayerAccount account, VerificationPurpose purpose)
        {
            IssuedVerificationCode issuedCode = _codeIssuer.Issue(unitOfWork.VerificationCodeRepository, account.PlayerAccountId, purpose);
            string localeCode = FindLocaleCode(unitOfWork.LocaleRepository, account.PlayerPreferences.LocaleId);
            Email sentEmail = Deliver(issuedCode, account.Email, localeCode);
            unitOfWork.VerificationCodeRepository.AddEmail(sentEmail);

            return sentEmail.SendEmailResult;
        }

        public SendEmailResult SendToNewEmail(IUnitOfWork unitOfWork, PlayerAccount account, string newEmail)
        {
            IssuedVerificationCode issuedCode = _codeIssuer.Issue(
                unitOfWork.VerificationCodeRepository,
                account.PlayerAccountId,
                VerificationPurpose.EmailChange);
            string localeCode = FindLocaleCode(unitOfWork.LocaleRepository, account.PlayerPreferences.LocaleId);
            Email sentEmail = Deliver(issuedCode, newEmail, localeCode);
            unitOfWork.VerificationCodeRepository.AddEmail(sentEmail);

            return sentEmail.SendEmailResult;
        }

        private Email Deliver(IssuedVerificationCode issuedCode, string destinationAddress, string localeCode)
        {
            VerificationCode storedCode = issuedCode.StoredCode;
            string subject = _emailComposer.ComposeSubject(storedCode.Purpose, localeCode);
            string body = _emailComposer.ComposeBody(storedCode.Purpose, issuedCode.PlainCode, localeCode);
            SendEmailResult sendEmailResult = _emailSender.Send(destinationAddress, subject, body);

            return new Email(storedCode.VerificationCodeId, destinationAddress, new EmailDelivery(storedCode.CreatedAt, sendEmailResult));
        }

        private static string FindLocaleCode(ILocaleRepository localeRepository, int localeId)
        {
            string localeCode = string.Empty;
            Locale locale = localeRepository.FindById(localeId);
            if (locale != null)
            {
                localeCode = locale.LocaleCode;
            }

            return localeCode;
        }
    }
}
