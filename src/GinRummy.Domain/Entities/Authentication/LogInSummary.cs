using System;

namespace GinRummy.Domain.Entities.Authentication
{
    public class LogInSummary
    {
        private LogInSummary(LogInResult logInResult, PlayerAccount account, AccessToken accessToken)
        {
            LogInResult = logInResult;
            Account = account;
            AccessToken = accessToken;
        }

        public LogInResult LogInResult { get; private set; }
        public PlayerAccount Account { get; private set; }
        public AccessToken AccessToken { get; private set; }
        public string SanctionReasonName { get; private set; }
        public DateTime? SanctionExpiresAt { get; private set; }

        public bool IsTwoFactorRequired
        {
            get { return (LogInResult == LogInResult.Accepted) && (AccessToken == null) ? true : false; }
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

            return new LogInSummary(LogInResult.Accepted, account, accessToken);
        }

        public static LogInSummary ForPendingTwoFactor(PlayerAccount account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            return new LogInSummary(LogInResult.Accepted, account, null);
        }

        public static LogInSummary ForRejected(LogInResult logInResult)
        {
            return new LogInSummary(logInResult, null, null);
        }

        public static LogInSummary ForBanned(string reasonName, DateTime? expiresAt)
        {
            LogInSummary logInSummary = new LogInSummary(LogInResult.AccountBanned, null, null)
            {
                SanctionReasonName = reasonName,
                SanctionExpiresAt = expiresAt
            };

            return logInSummary;
        }
    }
}
