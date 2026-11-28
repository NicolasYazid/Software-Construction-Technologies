using System;

using GinRummy.Application.Ports.DirectDuel;
using GinRummy.Application.Ports.Gameplay;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Contracts.Services.DirectDuel;

namespace GinRummy.Services.Notifiers
{
    public class ChallengeAnnouncer : IChallengeAnnouncer
    {
        private readonly OnlinePlayers<IDirectDuelCallback> _onlinePlayers;
        private readonly IRoundAnnouncer _roundAnnouncer;

        public ChallengeAnnouncer(OnlinePlayers<IDirectDuelCallback> onlinePlayers, IRoundAnnouncer roundAnnouncer)
        {
            _onlinePlayers = onlinePlayers ?? throw new ArgumentNullException(nameof(onlinePlayers));
            _roundAnnouncer = roundAnnouncer ?? throw new ArgumentNullException(nameof(roundAnnouncer));
        }

        public bool IsPlayerOnline(int playerId)
        {
            return _onlinePlayers.FindDispatcherOfPlayer(playerId) != null ? true : false;
        }

        public void AnnounceChallengeReceived(PendingChallenge challenge)
        {
            DuelPlayer challenger = challenge.Challenger;
            EnqueueNotice(
                challenge.Challenged.Id,
                callback => callback.OnChallengeReceived(challenger.Name, challenger.PublicTag, challenger.GuestSessionId));
        }

        public void AnnounceChallengeCancelled(PendingChallenge challenge)
        {
            DuelPlayer challenger = challenge.Challenger;
            EnqueueNotice(
                challenge.Challenged.Id,
                callback => callback.OnChallengeCancelled(challenger.PublicTag, challenger.GuestSessionId));
        }

        public void AnnounceChallengeDeclined(PendingChallenge challenge)
        {
            DuelPlayer challenged = challenge.Challenged;
            EnqueueNotice(
                challenge.Challenger.Id,
                callback => callback.OnChallengeDeclined(challenged.PublicTag, challenged.GuestSessionId));
        }

        public void AnnounceRoundStarted(ActiveMatch match)
        {
            lock (match.SyncRoot)
            {
                foreach (DuelPlayer player in match.Players)
                {
                    _roundAnnouncer.AnnounceRoundStarted(player.Id, match);
                }
            }
        }

        private void EnqueueNotice(int playerId, Action<IDirectDuelCallback> notice)
        {
            WcfCallbackDispatcher<IDirectDuelCallback> playerDispatcher = _onlinePlayers.FindDispatcherOfPlayer(playerId);
            if (playerDispatcher != null)
            {
                playerDispatcher.EnqueueNotice(notice);
            }
        }
    }
}
