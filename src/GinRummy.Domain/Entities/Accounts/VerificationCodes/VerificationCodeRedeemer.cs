using System;

using GinRummy.Domain.Ports.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.VerificationCodes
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

        public CheckVerificationCodeResult Redeem(
            IVerificationCodeRepository verificationCodeRepository,
            VerificationCode storedCode,
            string typedCode)
        {
            CheckVerificationCodeResult checkVerificationCodeResult = _codeChecker.Check(storedCode, typedCode);
            switch (checkVerificationCodeResult)
            {
                case CheckVerificationCodeResult.Valid:
                case CheckVerificationCodeResult.Expired:
                case CheckVerificationCodeResult.TooManyAttempts:
                    verificationCodeRepository.MarkAsUsed(storedCode.VerificationCodeId, _clock.UtcNow);
                    break;
                case CheckVerificationCodeResult.Incorrect:
                    checkVerificationCodeResult = RegisterFailedAttempt(verificationCodeRepository, storedCode);
                    break;
                default:
                    break;
            }

            return checkVerificationCodeResult;
        }

        private CheckVerificationCodeResult RegisterFailedAttempt(
            IVerificationCodeRepository verificationCodeRepository,
            VerificationCode storedCode)
        {
            CheckVerificationCodeResult checkVerificationCodeResult = CheckVerificationCodeResult.Incorrect;
            verificationCodeRepository.RegisterFailedAttempt(storedCode.VerificationCodeId);
            if ((storedCode.Attempts + AttemptJustRegistered) >= VerificationCodeChecker.MaxAttempts)
            {
                verificationCodeRepository.MarkAsUsed(storedCode.VerificationCodeId, _clock.UtcNow);
                checkVerificationCodeResult = CheckVerificationCodeResult.TooManyAttempts;
            }

            return checkVerificationCodeResult;
        }
    }
}
