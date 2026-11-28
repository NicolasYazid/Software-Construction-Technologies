using System;

namespace GinRummy.Domain.Entities.Authentication
{
    public class CodeRequestResult
    {
        private CodeRequestResult(CodeRequestStatus status, TimeSpan retryAfter)
        {
            Status = status;
            RetryAfter = retryAfter;
        }

        public CodeRequestStatus Status { get; private set; }

        public TimeSpan RetryAfter { get; private set; }

        public static CodeRequestResult ForSent()
        {
            return new CodeRequestResult(CodeRequestStatus.Sent, TimeSpan.Zero);
        }

        public static CodeRequestResult ForRejected(CodeRequestStatus status)
        {
            return new CodeRequestResult(status, TimeSpan.Zero);
        }

        public static CodeRequestResult ForLimitReached(TimeSpan retryAfter)
        {
            return new CodeRequestResult(CodeRequestStatus.ResendLimitReached, retryAfter);
        }
    }
}
