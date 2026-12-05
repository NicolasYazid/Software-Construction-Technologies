using System;

using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;

namespace GinRummy.Domain.Entities.Accounts.SignUp
{
    public class SignUpSummary
    {
        private SignUpSummary(SignUpResult signUpResult, PlayerAccount account, SendEmailResult sendEmailResult)
        {
            SignUpResult = signUpResult;
            Account = account;
            SendEmailResult = sendEmailResult;
        }

        public SignUpResult SignUpResult { get; private set; }

        public PlayerAccount Account { get; private set; }

        public SendEmailResult SendEmailResult { get; private set; }

        public bool IsVerificationCodeSent
        {
            get { return SendEmailResult == SendEmailResult.Sent ? true : false; }
        }

        public static SignUpSummary ForCreated(PlayerAccount account, SendEmailResult sendEmailResult)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            return new SignUpSummary(SignUpResult.Created, account, sendEmailResult);
        }

        public static SignUpSummary ForRejected(SignUpResult signUpResult)
        {
            return new SignUpSummary(signUpResult, null, SendEmailResult.Failed);
        }
    }
}
