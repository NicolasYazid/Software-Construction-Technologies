using System;

namespace GinRummy.Domain.Entities.AccountProtection
{
    public class AccountChangeResult
    {
        private AccountChangeResult(AccountChangeStatus status, TimeSpan retryAfter)
        {
            Status = status;
            RetryAfter = retryAfter;
        }

        public AccountChangeStatus Status { get; private set; }

        public TimeSpan RetryAfter { get; private set; }

        public static AccountChangeResult ForDone()
        {
            return new AccountChangeResult(AccountChangeStatus.Done, TimeSpan.Zero);
        }

        public static AccountChangeResult ForRejected(AccountChangeStatus status)
        {
            return new AccountChangeResult(status, TimeSpan.Zero);
        }

        public static AccountChangeResult ForLimitReached(TimeSpan retryAfter)
        {
            return new AccountChangeResult(AccountChangeStatus.ResendLimitReached, retryAfter);
        }
    }
}
