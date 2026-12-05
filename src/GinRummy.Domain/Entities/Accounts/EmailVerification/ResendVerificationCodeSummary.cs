using System;

namespace GinRummy.Domain.Entities.Accounts.EmailVerification
{
    public class ResendVerificationCodeSummary
    {
        private ResendVerificationCodeSummary(ResendVerificationCodeResult resendVerificationCodeResult, TimeSpan retryAfter)
        {
            ResendVerificationCodeResult = resendVerificationCodeResult;
            RetryAfter = retryAfter;
        }

        public ResendVerificationCodeResult ResendVerificationCodeResult { get; private set; }

        public TimeSpan RetryAfter { get; private set; }

        public static ResendVerificationCodeSummary ForSent()
        {
            return new ResendVerificationCodeSummary(ResendVerificationCodeResult.Sent, TimeSpan.Zero);
        }

        public static ResendVerificationCodeSummary ForRejected(ResendVerificationCodeResult resendVerificationCodeResult)
        {
            return new ResendVerificationCodeSummary(resendVerificationCodeResult, TimeSpan.Zero);
        }

        public static ResendVerificationCodeSummary ForLimitReached(TimeSpan retryAfter)
        {
            return new ResendVerificationCodeSummary(ResendVerificationCodeResult.ResendLimitReached, retryAfter);
        }
    }
}
