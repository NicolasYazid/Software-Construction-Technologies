using System;
using System.Data;

using GinRummy.Application.Ports.Gameplay;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Domain.Entities.Gameplay;

namespace GinRummy.Application.UseCases.Gameplay
{
    public class PlayRoundUseCase : IPlayRoundUseCase
    {
        private const int ReconnectionWindowSeconds = 60;
        private const int TurnTimeLimitMinutes = 5;
        private readonly MatchRegistry _matchRegistry;
        private readonly IRoundAnnouncer _roundAnnouncer;
        private readonly IMatchRecorder _matchRecorder;

        public PlayRoundUseCase(MatchRegistry matchRegistry, IRoundAnnouncer roundAnnouncer, IMatchRecorder matchRecorder)
        {
            _matchRegistry = matchRegistry ?? throw new ArgumentNullException(nameof(matchRegistry));
            _roundAnnouncer = roundAnnouncer ?? throw new ArgumentNullException(nameof(roundAnnouncer));
            _matchRecorder = matchRecorder ?? throw new ArgumentNullException(nameof(matchRecorder));
            TurnTimeLimit = TimeSpan.FromMinutes(TurnTimeLimitMinutes);
            _matchRegistry.MatchStarted += HandleMatchStarted;
        }

        // The time can be changed before a match starts, so a test can let a turn run out without waiting five minutes.
        public TimeSpan TurnTimeLimit { get; set; }

        public bool TakeFirstCard(int playerId)
        {
            return ApplyMove(playerId, activeMatch => activeMatch.TakeFirstCard(playerId));
        }

        public bool PassFirstCard(int playerId)
        {
            return ApplyMove(playerId, activeMatch => activeMatch.PassFirstCard(playerId));
        }

        public bool DrawFromStock(int playerId)
        {
            return ApplyMove(playerId, activeMatch => activeMatch.DrawFromStock(playerId));
        }

        public bool DrawFromDiscardPile(int playerId)
        {
            return ApplyMove(playerId, activeMatch => activeMatch.DrawFromDiscardPile(playerId));
        }

        public bool Discard(int playerId, Card card)
        {
            return ApplyMove(playerId, activeMatch => activeMatch.Discard(playerId, card));
        }

        public bool Knock(int playerId, Card discardedCard)
        {
            return ApplyMove(playerId, activeMatch => activeMatch.Knock(playerId, discardedCard));
        }

        public void ForfeitRound(int playerId)
        {
            ActiveMatch activeMatch = _matchRegistry.Find(playerId);
            if (activeMatch == null)
            {
                return;
            }

            lock (activeMatch.SyncRoot)
            {
                EndByForfeit(activeMatch, playerId);
            }
        }

        public void WaitForReconnection(int playerId)
        {
            ActiveMatch activeMatch = _matchRegistry.Find(playerId);
            if (activeMatch == null)
            {
                return;
            }

            lock (activeMatch.SyncRoot)
            {
                StartReconnectionWindow(activeMatch, playerId);
                _roundAnnouncer.AnnounceOpponentDisconnected(activeMatch.FindOpponent(playerId).Id);
            }
        }

        public bool Rejoin(int playerId)
        {
            ActiveMatch activeMatch = _matchRegistry.Find(playerId);
            bool hasMatchToShow;
            if (activeMatch == null)
            {
                hasMatchToShow = AnnouncePendingVictory(playerId);
            }
            else
            {
                RejoinMatch(activeMatch, playerId);
                hasMatchToShow = true;
            }

            return hasMatchToShow;
        }

        private void HandleMatchStarted(object sender, ActiveMatch activeMatch)
        {
            lock (activeMatch.SyncRoot)
            {
                StartTurn(activeMatch);
                foreach (DuelPlayer player in activeMatch.Players)
                {
                    if (!_roundAnnouncer.IsPlayerOnline(player.Id))
                    {
                        StartReconnectionWindow(activeMatch, player.Id);
                    }
                }
            }
        }

        private void RejoinMatch(ActiveMatch activeMatch, int playerId)
        {
            lock (activeMatch.SyncRoot)
            {
                int opponentId = activeMatch.FindOpponent(playerId).Id;
                if (activeMatch.StopWaitingForReconnection(playerId))
                {
                    _roundAnnouncer.AnnounceOpponentReconnected(opponentId);
                }

                if (activeMatch.IsWaitingForReconnection(opponentId))
                {
                    _roundAnnouncer.AnnounceOpponentDisconnected(playerId);
                }

                _roundAnnouncer.AnnounceRoundChanged(playerId, activeMatch);
            }
        }

        // The match is paused until the disconnected player comes back, so no move is accepted meanwhile.
        private bool ApplyMove(int playerId, Func<ActiveMatch, bool> play)
        {
            ActiveMatch activeMatch = _matchRegistry.Find(playerId);
            bool isAccepted = false;
            if (activeMatch != null)
            {
                lock (activeMatch.SyncRoot)
                {
                    isAccepted = !activeMatch.IsPaused && play(activeMatch) ? true : false;
                    if (isAccepted)
                    {
                        AnnounceMove(activeMatch);
                    }
                }
            }

            return isAccepted;
        }

        private void AnnounceMove(ActiveMatch activeMatch)
        {
            if (activeMatch.Round.RoundState == RoundState.Finished)
            {
                FinishRound(activeMatch);
            }
            else
            {
                StartTurnWhenHandedOver(activeMatch);
                AnnounceToPlayers(activeMatch, _roundAnnouncer.AnnounceRoundChanged);
            }
        }

        // Taking a card leaves the turn with the same player, who still has to discard,
        // so the time and the saved point of the round stay the ones from the start of the turn.
        private void StartTurnWhenHandedOver(ActiveMatch activeMatch)
        {
            if (activeMatch.Round.RoundState != RoundState.Discard)
            {
                StartTurn(activeMatch);
            }
        }

        private void StartTurn(ActiveMatch activeMatch)
        {
            StartTurnTimer(activeMatch);
            SaveTurn(activeMatch);
        }

        private void SaveTurn(ActiveMatch activeMatch)
        {
            try
            {
                _matchRecorder.RecordTurn(activeMatch);
            }
            catch (DataException)
            {
                // A turn that cannot be saved only leaves an older point to recover the match from,
                // so the players go on with the match instead of losing the move they just made.
            }
        }

        private void FinishRound(ActiveMatch activeMatch)
        {
            activeMatch.Match.ScoreFinishedRound();
            AnnounceToPlayers(activeMatch, _roundAnnouncer.AnnounceRoundFinished);
            if (activeMatch.Match.IsOver)
            {
                activeMatch.StopTurnTimer();
                _matchRegistry.Remove(activeMatch);
                _matchRecorder.RecordEnd(activeMatch, activeMatch.Match.WinnerId.Value);
            }
            else
            {
                _matchRegistry.DealNextRound(activeMatch);
                StartTurn(activeMatch);
                AnnounceToPlayers(activeMatch, _roundAnnouncer.AnnounceRoundChanged);
            }
        }

        private void ForfeitAfterDisconnection(ActiveMatch activeMatch, int playerId)
        {
            lock (activeMatch.SyncRoot)
            {
                if (activeMatch.IsWaitingForReconnection(playerId))
                {
                    EndOnTimerThread(() => EndAfterDisconnection(activeMatch, playerId));
                }
            }
        }

        private void ForfeitAfterInactivity(ActiveMatch activeMatch)
        {
            EndOnTimerThread(() => EndByInactivity(activeMatch));
        }

        private void StartTurnTimer(ActiveMatch activeMatch)
        {
            activeMatch.StartTurnTimer(TurnTimeLimit, () => ForfeitAfterInactivity(activeMatch));
        }

        private void StartReconnectionWindow(ActiveMatch activeMatch, int playerId)
        {
            activeMatch.WaitForReconnection(
                playerId,
                TimeSpan.FromSeconds(ReconnectionWindowSeconds),
                () => ForfeitAfterDisconnection(activeMatch, playerId));
        }

        private bool AnnouncePendingVictory(int playerId)
        {
            bool hasPendingVictory = _matchRegistry.TakePendingVictory(playerId);
            if (hasPendingVictory)
            {
                _roundAnnouncer.AnnounceOpponentLeft(playerId);
            }

            return hasPendingVictory;
        }

        private void EndAfterDisconnection(ActiveMatch activeMatch, int playerId)
        {
            int opponentId = activeMatch.FindOpponent(playerId).Id;
            if (activeMatch.IsWaitingForReconnection(opponentId))
            {
                EndWithoutWinner(activeMatch);
            }
            else
            {
                EndByForfeit(activeMatch, playerId);
            }
        }

        // The player who let the time of the turn run out leaves the match the same way as one who forfeits it.
        private void EndByInactivity(ActiveMatch activeMatch)
        {
            int inactivePlayerId = activeMatch.Round.CurrentPlayerId;
            _roundAnnouncer.AnnounceTurnTimedOut(inactivePlayerId);
            EndByForfeit(activeMatch, inactivePlayerId);
        }

        private void EndWithoutWinner(ActiveMatch activeMatch)
        {
            if (_matchRegistry.Remove(activeMatch))
            {
                activeMatch.StopWaitingForReconnections();
                activeMatch.StopTurnTimer();
                _matchRecorder.RecordEndWithoutWinner(activeMatch);
            }
        }

        private void EndByForfeit(ActiveMatch activeMatch, int forfeitingPlayerId)
        {
            if (_matchRegistry.Remove(activeMatch))
            {
                int winnerId = activeMatch.FindOpponent(forfeitingPlayerId).Id;
                if (activeMatch.IsWaitingForReconnection(winnerId))
                {
                    _matchRegistry.KeepPendingVictory(winnerId);
                }

                activeMatch.StopWaitingForReconnections();
                activeMatch.StopTurnTimer();
                _roundAnnouncer.AnnounceOpponentLeft(winnerId);
                _matchRecorder.RecordEnd(activeMatch, winnerId);
            }
        }

        private static void EndOnTimerThread(Action endMatch)
        {
            try
            {
                endMatch();
            }
            catch (DataException)
            {
                // A timer ends the match on its own thread, where an unhandled error would stop the whole server,
                // so a match result that cannot be saved does not take the other matches down with it.
            }
        }

        private static void AnnounceToPlayers(ActiveMatch activeMatch, Action<int, ActiveMatch> announce)
        {
            foreach (DuelPlayer player in activeMatch.Players)
            {
                announce(player.Id, activeMatch);
            }
        }
    }
}
