using System;

using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.Accounts.Credentials;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.LogIn
{
    // A step that was not reached has no result. The fields are always validated, so only their result is never empty.
    // A nullable property hides its enum inside this class, so those values are written with their namespace.
    public class LogInSummary
    {
        private LogInSummary()
        {
            ValidateFieldsResult = ValidateFieldsResult.Valid;
        }

        public ValidateFieldsResult ValidateFieldsResult { get; private set; }
        public CheckCredentialsResult? CheckCredentialsResult { get; private set; }
        public CheckVerificationCodeResult? CheckVerificationCodeResult { get; private set; }
        public LogInResult? LogInResult { get; private set; }
        public CheckSendLimitResult? CheckSendLimitResult { get; private set; }
        public PlayerAccount Account { get; private set; }
        public AccessToken AccessToken { get; private set; }
        public string BanReasonKey { get; private set; }
        public string BanMessageKey { get; private set; }

        public bool IsTwoFactorRequired
        {
            get { return (LogInResult == LogIn.LogInResult.Accepted) && (AccessToken == null) ? true : false; }
        }

        public static LogInSummary ForSignedIn(PlayerAccount account, AccessToken accessToken)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            if (accessToken == null)
            {
                throw new ArgumentNullException(nameof(accessToken));
            }

            return new LogInSummary
            {
                LogInResult = LogIn.LogInResult.Accepted,
                Account = account,
                AccessToken = accessToken
            };
        }

        public static LogInSummary ForPendingTwoFactor(PlayerAccount account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            return new LogInSummary
            {
                LogInResult = LogIn.LogInResult.Accepted,
                CheckSendLimitResult = VerificationCodes.CheckSendLimitResult.Allowed,
                Account = account
            };
        }

        public static LogInSummary ForRejected(ValidateFieldsResult validateFieldsResult)
        {
            return new LogInSummary { ValidateFieldsResult = validateFieldsResult };
        }

        public static LogInSummary ForRejected(CheckCredentialsResult checkCredentialsResult)
        {
            return new LogInSummary { CheckCredentialsResult = checkCredentialsResult };
        }

        public static LogInSummary ForRejected(CheckVerificationCodeResult checkVerificationCodeResult)
        {
            return new LogInSummary { CheckVerificationCodeResult = checkVerificationCodeResult };
        }

        public static LogInSummary ForRejected(LogInResult logInResult)
        {
            return new LogInSummary { LogInResult = logInResult };
        }

        public static LogInSummary ForRejected(CheckSendLimitResult checkSendLimitResult)
        {
            return new LogInSummary { CheckSendLimitResult = checkSendLimitResult };
        }

        public static LogInSummary ForBanned(string reasonKey, string messageKey)
        {
            LogInSummary logInSummary = new LogInSummary
            {
                LogInResult = LogIn.LogInResult.AccountBanned,
                BanReasonKey = reasonKey,
                BanMessageKey = messageKey
            };

            return logInSummary;
        }

        public void RegisterValidCredentials()
        {
            CheckCredentialsResult = Credentials.CheckCredentialsResult.Valid;
        }

        public void RegisterValidCode()
        {
            CheckVerificationCodeResult = VerificationCodes.CheckVerificationCodeResult.Valid;
        }
    }
}
