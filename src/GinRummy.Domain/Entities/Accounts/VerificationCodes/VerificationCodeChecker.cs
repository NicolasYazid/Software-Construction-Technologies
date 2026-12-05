using System;
using System.Linq;

using GinRummy.Domain.Ports.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.VerificationCodes
{
    public class VerificationCodeChecker
    {
        public const int CodeLength = 6;

        public const int MaxAttempts = 3;

        private readonly IVerificationCodeHasher _codeHasher;
        private readonly IClock _clock;

        public VerificationCodeChecker(IVerificationCodeHasher codeHasher, IClock clock)
        {
            _codeHasher = codeHasher ?? throw new ArgumentNullException(nameof(codeHasher));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public CheckVerificationCodeResult Check(VerificationCode stored, string typedCode)
        {
            if (stored == null)
            {
                throw new ArgumentNullException(nameof(stored));
            }

            CheckVerificationCodeResult checkVerificationCodeResult;

            if (!HasValidFormat(typedCode))
            {
                checkVerificationCodeResult = CheckVerificationCodeResult.InvalidFormat;
            }
            else if (stored.UsedAt.HasValue)
            {
                checkVerificationCodeResult = CheckVerificationCodeResult.AlreadyUsed;
            }
            else if (stored.ExpiresAt <= _clock.UtcNow)
            {
                checkVerificationCodeResult = CheckVerificationCodeResult.Expired;
            }
            else if (stored.Attempts >= MaxAttempts)
            {
                checkVerificationCodeResult = CheckVerificationCodeResult.TooManyAttempts;
            }
            else if (_codeHasher.VerifyCode(typedCode, stored.CodeHash))
            {
                checkVerificationCodeResult = CheckVerificationCodeResult.Valid;
            }
            else
            {
                checkVerificationCodeResult = CheckVerificationCodeResult.Incorrect;
            }

            return checkVerificationCodeResult;
        }

        private static bool HasValidFormat(string typedCode)
        {
            bool hasExpectedLength = (typedCode != null) && (typedCode.Length == CodeLength) ? true : false;

            return hasExpectedLength && typedCode.All(IsAsciiDigit) ? true : false;
        }

        private static bool IsAsciiDigit(char character)
        {
            return (character >= '0') && (character <= '9') ? true : false;
        }
    }
}
