using System;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.DirectDuel
{
    public class Challenge
    {
        public const int ChallengeStateNameMaxLength = 20;

        public Challenge(int challengerPlayerAccountId, int challengedPlayerAccountId, ValidityPeriod lifetime)
        {
            if (lifetime == null)
            {
                throw new ArgumentNullException(nameof(lifetime));
            }

            ValidatePlayerAccountIds(challengerPlayerAccountId, challengedPlayerAccountId);
            ValidateExpiration(lifetime.CreatedAt, lifetime.ExpiresAt);

            ChallengerPlayerAccountId = challengerPlayerAccountId;
            ChallengedPlayerAccountId = challengedPlayerAccountId;
            ChallengeStateName = ChallengeState.Sent.ToString();
            CreatedAt = lifetime.CreatedAt;
            ExpiresAt = lifetime.ExpiresAt;
        }

        protected Challenge()
        {
        }

        public int ChallengeId { get; private set; }

        public int ChallengerPlayerAccountId { get; private set; }

        public int ChallengedPlayerAccountId { get; private set; }

        public string ChallengeStateName { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime ExpiresAt { get; private set; }

        public DateTime? ResolvedAt { get; private set; }

        public int? MatchSessionId { get; private set; }

        public virtual PlayerAccount Challenger { get; private set; }

        public virtual PlayerAccount Challenged { get; private set; }

        public ChallengeState ChallengeState
        {
            get { return (ChallengeState)Enum.Parse(typeof(ChallengeState), ChallengeStateName); }
        }

        public bool IsPending
        {
            get { return ChallengeState == ChallengeState.Sent ? true : false; }
        }

        public bool IsExpiredAt(DateTime moment)
        {
            return IsPending && (moment >= ExpiresAt) ? true : false;
        }

        public void Accept(int matchSessionId, DateTime resolvedAt)
        {
            if (matchSessionId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(matchSessionId),
                    "The ID of the match session created when the challenge is accepted must be positive.");
            }

            Resolve(ChallengeState.Accepted, resolvedAt);
            MatchSessionId = matchSessionId;
        }

        public void Decline(DateTime resolvedAt)
        {
            Resolve(ChallengeState.Declined, resolvedAt);
        }

        public void Cancel(DateTime resolvedAt)
        {
            Resolve(ChallengeState.Cancelled, resolvedAt);
        }

        public void Expire(DateTime resolvedAt)
        {
            Resolve(ChallengeState.Expired, resolvedAt);
        }

        private void Resolve(ChallengeState challengeState, DateTime resolvedAt)
        {
            if (!IsPending)
            {
                throw new InvalidOperationException("Only a pending challenge can be resolved.");
            }

            if (resolvedAt < CreatedAt)
            {
                throw new ArgumentOutOfRangeException(nameof(resolvedAt), "A challenge cannot be resolved before it was sent.");
            }

            ChallengeStateName = challengeState.ToString();
            ResolvedAt = resolvedAt;
        }

        private static void ValidatePlayerAccountIds(int challengerPlayerAccountId, int challengedPlayerAccountId)
        {
            if (challengerPlayerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(challengerPlayerAccountId),
                    "The ID of the player account sending the challenge must be positive.");
            }

            if (challengedPlayerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(challengedPlayerAccountId),
                    "The ID of the player account receiving the challenge must be positive.");
            }

            if (challengerPlayerAccountId == challengedPlayerAccountId)
            {
                throw new ArgumentException(
                    "The ID of the player account sending the challenge and the ID of the player account receiving it are the same. "
                    + "A player cannot challenge themselves.", nameof(challengedPlayerAccountId));
            }
        }

        private static void ValidateExpiration(DateTime createdAt, DateTime expiresAt)
        {
            if (expiresAt <= createdAt)
            {
                throw new ArgumentException("A challenge must expire after it was created.", nameof(expiresAt));
            }
        }
    }
}
