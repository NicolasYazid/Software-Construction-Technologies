using System;

using GinRummy.Domain.Entities.AccountProtection;

namespace GinRummy.Domain.Entities.Authentication
{
    public class SignUpResult
    {
        private SignUpResult(SignUpStatus status, PlayerAccount account, SendEmailResult sendEmailResult)
        {
            Status = status;
            Account = account;
            SendEmailResult = sendEmailResult;
        }

        public SignUpStatus Status { get; private set; }

        public PlayerAccount Account { get; private set; }

        public SendEmailResult SendEmailResult { get; private set; }

        public bool IsVerificationCodeSent
        {
            get { return SendEmailResult == SendEmailResult.Sent ? true : false; }
        }

        public static SignUpResult ForCreated(PlayerAccount account, SendEmailResult sendEmailResult)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            return new SignUpResult(SignUpStatus.Created, account, sendEmailResult);
        }

        public static SignUpResult ForRejected(SignUpStatus status)
        {
            return new SignUpResult(status, null, SendEmailResult.Failed);
        }
    }
}
