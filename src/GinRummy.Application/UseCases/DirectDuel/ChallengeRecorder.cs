using System;
using System.Linq;

using GinRummy.Application.Ports.DirectDuel;
using GinRummy.Domain.Entities.DirectDuel;
using GinRummy.Domain.Entities.Gameplay.MatchSessions;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.DirectDuel
{
    // The table of challenges points to two accounts, so a challenge that involves a guest is never written to it.
    // The match it starts is still saved, because a seat of a match can belong to a guest.
    public class ChallengeRecorder : IChallengeRecorder
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly IClock _clock;

        public ChallengeRecorder(Func<IUnitOfWork> unitOfWorkFactory, IClock clock)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public void RecordSent(PendingChallenge challenge)
        {
            if (challenge.HasGuest)
            {
                return;
            }

            Challenge sentChallenge = new Challenge(
                challenge.Challenger.Id,
                challenge.Challenged.Id,
                new ValidityPeriod(challenge.SentAt, challenge.ExpiresAt));
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                unitOfWork.ChallengeRepository.Add(sentChallenge);
                unitOfWork.Commit();
            }
        }

        public void RecordCancelled(PendingChallenge challenge)
        {
            Resolve(challenge, (storedChallenge, resolvedAt) => storedChallenge.Cancel(resolvedAt));
        }

        public void RecordDeclined(PendingChallenge challenge)
        {
            Resolve(challenge, (storedChallenge, resolvedAt) => storedChallenge.Decline(resolvedAt));
        }

        public void RecordExpired(PendingChallenge challenge)
        {
            Resolve(challenge, (storedChallenge, resolvedAt) => storedChallenge.Expire(resolvedAt));
        }

        public void RecordAccepted(PendingChallenge challenge)
        {
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                DateTime acceptedAt = _clock.UtcNow;
                int matchSessionId = StartMatchSession(unitOfWork, challenge, acceptedAt);
                Challenge storedChallenge = !challenge.HasGuest ? FindPendingChallenge(unitOfWork, challenge) : null;
                if (storedChallenge != null)
                {
                    storedChallenge.Accept(matchSessionId, acceptedAt);
                }

                unitOfWork.Commit();
            }
        }

        private void Resolve(PendingChallenge challenge, Action<Challenge, DateTime> resolve)
        {
            if (challenge.HasGuest)
            {
                return;
            }

            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                Challenge storedChallenge = FindPendingChallenge(unitOfWork, challenge);
                if (storedChallenge != null)
                {
                    resolve(storedChallenge, _clock.UtcNow);
                    unitOfWork.Commit();
                }
            }
        }

        private static int StartMatchSession(IUnitOfWork unitOfWork, PendingChallenge challenge, DateTime startedAt)
        {
            MatchSession matchSession = new MatchSession();
            matchSession.Start(startedAt);
            unitOfWork.MatchRepository.Add(matchSession);
            unitOfWork.MatchRepository.AddParticipant(CreateParticipant(matchSession.MatchSessionId, challenge.Challenger));
            MatchParticipant firstToPlay = CreateParticipant(matchSession.MatchSessionId, challenge.Challenged);
            unitOfWork.MatchRepository.AddParticipant(firstToPlay);
            matchSession.GiveTurnTo(firstToPlay.MatchParticipantId);

            return matchSession.MatchSessionId;
        }

        private static MatchParticipant CreateParticipant(int matchSessionId, DuelPlayer player)
        {
            return player.IsGuest
                ? MatchParticipant.ForGuest(matchSessionId, player.GuestSessionId.Value)
                : MatchParticipant.ForPlayer(matchSessionId, player.Id);
        }

        private static Challenge FindPendingChallenge(IUnitOfWork unitOfWork, PendingChallenge challenge)
        {
            return unitOfWork.ChallengeRepository.GetPendingSentBy(challenge.Challenger.Id)
                .Where(storedChallenge => storedChallenge.ChallengedPlayerAccountId == challenge.Challenged.Id)
                .OrderByDescending(storedChallenge => storedChallenge.ChallengeId)
                .FirstOrDefault();
        }
    }
}
