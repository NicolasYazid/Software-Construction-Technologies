using System;

using GinRummy.Application.Ports.DirectDuel;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Domain.Entities.DirectDuel;

namespace GinRummy.Application.UseCases.DirectDuel
{
    public class ChallengeUseCase : IChallengeUseCase
    {
        private readonly DuelPlayerDirectory _playerDirectory;
        private readonly ChallengeBoard _challengeBoard;
        private readonly IChallengeAnnouncer _challengeAnnouncer;

        public ChallengeUseCase(
            DuelPlayerDirectory playerDirectory,
            ChallengeBoard challengeBoard,
            IChallengeAnnouncer challengeAnnouncer)
        {
            _playerDirectory = playerDirectory ?? throw new ArgumentNullException(nameof(playerDirectory));
            _challengeBoard = challengeBoard ?? throw new ArgumentNullException(nameof(challengeBoard));
            _challengeAnnouncer = challengeAnnouncer ?? throw new ArgumentNullException(nameof(challengeAnnouncer));
        }

        public ChallengePlayerResult Challenge(int challengerId, int? challengedPublicTag, int? challengedGuestSessionId)
        {
            ChallengePlayerResult challengePlayerResult = ChallengePlayerResult.AccountSuspended;
            if (_playerDirectory.CanDuel(challengerId))
            {
                challengePlayerResult = Post(_playerDirectory.CreateChallenge(challengerId, challengedPublicTag, challengedGuestSessionId));
            }

            return challengePlayerResult;
        }

        public void Cancel(int challengerId)
        {
            PendingChallenge cancelledChallenge = _challengeBoard.Cancel(challengerId);
            if (cancelledChallenge != null)
            {
                _challengeAnnouncer.AnnounceChallengeCancelled(cancelledChallenge);
            }
        }

        public ChallengePlayerResult Accept(int challengedId, int? challengerPublicTag, int? challengerGuestSessionId)
        {
            ChallengePlayerResult challengePlayerResult = ChallengePlayerResult.AccountSuspended;
            ActiveMatch startedMatch = null;
            if (_playerDirectory.CanDuel(challengedId))
            {
                challengePlayerResult = _challengeBoard.Accept(
                    challengedId,
                    challengerPublicTag,
                    challengerGuestSessionId,
                    out startedMatch);
            }

            if (challengePlayerResult == ChallengePlayerResult.Done)
            {
                _challengeAnnouncer.AnnounceRoundStarted(startedMatch);
            }

            return challengePlayerResult;
        }

        public ChallengePlayerResult Decline(int challengedId, int? challengerPublicTag, int? challengerGuestSessionId)
        {
            ChallengePlayerResult challengePlayerResult = ChallengePlayerResult.ChallengeExpired;
            PendingChallenge declinedChallenge = _challengeBoard.Decline(challengedId, challengerPublicTag, challengerGuestSessionId);
            if (declinedChallenge != null)
            {
                _challengeAnnouncer.AnnounceChallengeDeclined(declinedChallenge);
                challengePlayerResult = ChallengePlayerResult.Done;
            }

            return challengePlayerResult;
        }

        private ChallengePlayerResult Post(PendingChallenge challenge)
        {
            ChallengePlayerResult challengePlayerResult;
            if (challenge == null)
            {
                challengePlayerResult = ChallengePlayerResult.PlayerNotFound;
            }
            else if (!_challengeAnnouncer.IsPlayerOnline(challenge.Challenged.Id))
            {
                challengePlayerResult = ChallengePlayerResult.PlayerNotAvailable;
            }
            else
            {
                challengePlayerResult = _challengeBoard.Post(challenge);
            }

            if (challengePlayerResult == ChallengePlayerResult.Done)
            {
                _challengeAnnouncer.AnnounceChallengeReceived(challenge);
            }

            return challengePlayerResult;
        }
    }
}