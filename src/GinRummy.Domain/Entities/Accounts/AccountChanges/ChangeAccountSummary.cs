using System;

namespace GinRummy.Domain.Entities.Accounts.AccountChanges
{
    public class ChangeAccountSummary
    {
        private ChangeAccountSummary(ChangeAccountResult changeAccountResult, TimeSpan retryAfter)
        {
            ChangeAccountResult = changeAccountResult;
            RetryAfter = retryAfter;
        }

        public ChangeAccountResult ChangeAccountResult { get; private set; }

        public TimeSpan RetryAfter { get; private set; }

        public static ChangeAccountSummary ForDone()
        {
            return new ChangeAccountSummary(ChangeAccountResult.Done, TimeSpan.Zero);
        }

        public static ChangeAccountSummary ForRejected(ChangeAccountResult changeAccountResult)
        {
            return new ChangeAccountSummary(changeAccountResult, TimeSpan.Zero);
        }

        public static ChangeAccountSummary ForLimitReached(TimeSpan retryAfter)
        {
            return new ChangeAccountSummary(ChangeAccountResult.ResendLimitReached, retryAfter);
        }
    }
}
