using System;

using GinRummy.Domain.Ports.AccountProtection;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.AccountProtection
{
    public class VerificationCodeRedeemer
    {
        private const int AttemptJustRegistered = 1;
        private readonly VerificationCodeChecker _codeChecker;
        private readonly IClock _clock;

        public VerificationCodeRedeemer(VerificationCodeChecker codeChecker, IClock clock)
        {
            _codeChecker = codeChecker ?? throw new ArgumentNullException(nameof(codeChecker));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public CheckVerificationCodeResult Redeem(IVerificationCodeRepository codes, VerificationCode storedCode, string typedCode)
        {
            CheckVerificationCodeResult checkVerificationCodeResult = _codeChecker.Check(storedCode, typedCode);
            switch (checkVerificationCodeResult)
            {
                case CheckVerificationCodeResult.Valid:
                case CheckVerificationCodeResult.Expired:
                case CheckVerificationCodeResult.TooManyAttempts:
                    codes.MarkAsUsed(storedCode.VerificationCodeId, _clock.UtcNow);
                    break;
                case CheckVerificationCodeResult.Incorrect:
                    checkVerificationCodeResult = RegisterFailedAttempt(codes, storedCode);
                    break;
                default:
                    break;
            }

            return checkVerificationCodeResult;
        }

        private CheckVerificationCodeResult RegisterFailedAttempt(IVerificationCodeRepository codes, VerificationCode storedCode)
        {
            CheckVerificationCodeResult checkVerificationCodeResult = CheckVerificationCodeResult.Incorrect;
            codes.RegisterFailedAttempt(storedCode.VerificationCodeId);
            if ((storedCode.Attempts + AttemptJustRegistered) >= VerificationCodeChecker.MaxAttempts)
            {
                codes.MarkAsUsed(storedCode.VerificationCodeId, _clock.UtcNow);
                checkVerificationCodeResult = CheckVerificationCodeResult.TooManyAttempts;
            }

            return checkVerificationCodeResult;
        }
    }
}
