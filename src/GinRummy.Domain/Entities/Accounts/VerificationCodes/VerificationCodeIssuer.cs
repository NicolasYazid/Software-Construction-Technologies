using System;
using System.Collections.Generic;

using GinRummy.Domain.Ports.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.VerificationCodes
{
    public class VerificationCodeIssuer
    {
        public const int LifetimeMinutes = 10;
        public const int ResendCooldownSeconds = 60;
        public const int MaxCodesPerWindow = 5;
        public const int LimitWindowMinutes = 60;
        private readonly IVerificationCodeGenerator _codeGenerator;
        private readonly IVerificationCodeHasher _codeHasher;
        private readonly IClock _clock;

        public VerificationCodeIssuer(IVerificationCodeGenerator codeGenerator, IVerificationCodeHasher codeHasher, IClock clock)
        {
            _codeGenerator = codeGenerator ?? throw new ArgumentNullException(nameof(codeGenerator));
            _codeHasher = codeHasher ?? throw new ArgumentNullException(nameof(codeHasher));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public bool CanIssue(IVerificationCodeRepository verificationCodeRepository, int playerAccountId, VerificationPurpose purpose)
        {
            return FindIssueWait(verificationCodeRepository, playerAccountId, purpose) == TimeSpan.Zero ? true : false;
        }

        // A new code needs both the cooldown and the window to allow it, so the longer of the two waits is the one that counts.
        public TimeSpan FindIssueWait(
            IVerificationCodeRepository verificationCodeRepository,
            int playerAccountId,
            VerificationPurpose purpose)
        {
            DateTime moment = _clock.UtcNow;
            TimeSpan cooldownWait = FindCooldownWait(verificationCodeRepository.FindMostRecent(playerAccountId, purpose), moment);
            DateTime windowStart = moment.AddMinutes(-LimitWindowMinutes);
            TimeSpan windowWait = FindWindowWait(verificationCodeRepository.FindCreatedSince(playerAccountId, purpose, windowStart),
                moment);

            return (cooldownWait > windowWait) ? cooldownWait : windowWait;
        }

        // The callers ask for the wait first, so the limits are not checked again here.
        public IssuedVerificationCode Issue(
            IVerificationCodeRepository verificationCodeRepository,
            int playerAccountId,
            VerificationPurpose purpose)
        {
            DateTime issuedAt = _clock.UtcNow;
            VerificationCode previousCode = verificationCodeRepository.FindMostRecent(playerAccountId, purpose);
            if ((previousCode != null) && IsPending(previousCode, issuedAt))
            {
                verificationCodeRepository.MarkAsUsed(previousCode.VerificationCodeId, issuedAt);
            }

            string plainCode = _codeGenerator.GenerateCode();
            DateTime expiresAt = issuedAt.AddMinutes(LifetimeMinutes);
            VerificationCode storedCode = new VerificationCode(
                new VerificationRequest(playerAccountId, purpose),
                _codeHasher.ComputeHash(plainCode),
                new ValidityPeriod(issuedAt, expiresAt));
            verificationCodeRepository.Add(storedCode);

            return new IssuedVerificationCode(storedCode, plainCode);
        }

        private static TimeSpan FindCooldownWait(VerificationCode previousCode, DateTime moment)
        {
            TimeSpan cooldownWait = TimeSpan.Zero;
            if (previousCode != null)
            {
                DateTime allowedAt = previousCode.CreatedAt.AddSeconds(ResendCooldownSeconds);
                if (allowedAt > moment)
                {
                    cooldownWait = allowedAt - moment;
                }
            }

            return cooldownWait;
        }

        private static TimeSpan FindWindowWait(IList<VerificationCode> recentCodes, DateTime moment)
        {
            TimeSpan windowWait = TimeSpan.Zero;
            if (recentCodes.Count >= MaxCodesPerWindow)
            {
                VerificationCode codeThatFreesRoom = recentCodes[recentCodes.Count - MaxCodesPerWindow];
                windowWait = codeThatFreesRoom.CreatedAt.AddMinutes(LimitWindowMinutes) - moment;
            }

            return windowWait;
        }

        private static bool IsPending(VerificationCode code, DateTime moment)
        {
            return !code.UsedAt.HasValue && (code.ExpiresAt > moment) ? true : false;
        }
    }
}
