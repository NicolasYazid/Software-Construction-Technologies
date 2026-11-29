using System;
using System.Linq;

using GinRummy.Application.Ports.DirectDuel;
using GinRummy.Domain.Entities.DirectDuel;
using GinRummy.Domain.Entities.Gameplay;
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
                int gameSessionId = StartGameSession(unitOfWork, challenge, acceptedAt);
                Challenge storedChallenge = !challenge.HasGuest ? FindPendingChallenge(unitOfWork, challenge) : null;
                if (storedChallenge != null)
                {
                    storedChallenge.Accept(gameSessionId, acceptedAt);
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

        private static int StartGameSession(IUnitOfWork unitOfWork, PendingChallenge challenge, DateTime startedAt)
        {
            GameSession gameSession = new GameSession();
            gameSession.Start(startedAt);
            unitOfWork.GameRepository.Add(gameSession);
            unitOfWork.GameRepository.AddParticipant(CreateParticipant(gameSession.GameSessionId, challenge.Challenger));
            GameParticipant firstToPlay = CreateParticipant(gameSession.GameSessionId, challenge.Challenged);
            unitOfWork.GameRepository.AddParticipant(firstToPlay);
            gameSession.GiveTurnTo(firstToPlay.GameParticipantId);

            return gameSession.GameSessionId;
        }

        private static GameParticipant CreateParticipant(int gameSessionId, DuelPlayer player)
        {
            return player.IsGuest
                ? GameParticipant.ForGuest(gameSessionId, player.GuestSessionId.Value)
                : GameParticipant.ForPlayer(gameSessionId, player.Id);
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
