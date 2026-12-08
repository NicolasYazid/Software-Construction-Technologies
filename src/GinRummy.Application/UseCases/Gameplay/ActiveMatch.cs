using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Domain.Entities.Gameplay;

namespace GinRummy.Application.UseCases.Gameplay
{
    public class ActiveMatch
    {
        private readonly List<DuelPlayer> _players;
        private readonly Dictionary<int, Timer> _reconnectionTimersByPlayerId;
        private readonly Stopwatch _turnStopwatch;
        private Timer _turnTimer;
        private TimeSpan _turnTimeLimit;
        private int _turnNumber;

        public ActiveMatch(Match match, DuelPlayer dealer, DuelPlayer nonDealer)
        {
            Match = match ?? throw new ArgumentNullException(nameof(match));
            _players = new List<DuelPlayer> { dealer, nonDealer };
            _reconnectionTimersByPlayerId = new Dictionary<int, Timer>();
            _turnStopwatch = new Stopwatch();
            SyncRoot = new object();
            Record(RoundMoveKind.Dealt, dealer.Id, null);
        }

        public Match Match { get; private set; }

        public Round Round
        {
            get { return Match.CurrentRound; }
        }

        public object SyncRoot { get; private set; }

        public bool IsPaused
        {
            get { return _reconnectionTimersByPlayerId.Count > 0 ? true : false; }
        }

        public IReadOnlyList<DuelPlayer> Players
        {
            get { return _players; }
        }

        public int? KnockerId { get; private set; }

        public RoundMoveKind LastMove { get; private set; }

        public int LastMoverId { get; private set; }

        public Card LastMoveCard { get; private set; }

        public TimeSpan TurnTimeLeft
        {
            get
            {
                TimeSpan timeLeft = _turnTimeLimit - _turnStopwatch.Elapsed;

                return timeLeft > TimeSpan.Zero ? timeLeft : TimeSpan.Zero;
            }
        }

        public DuelPlayer FindPlayer(int playerId)
        {
            return _players.First(player => player.Id == playerId);
        }

        public DuelPlayer FindOpponent(int playerId)
        {
            return _players.First(player => player.Id != playerId);
        }

        public bool TakeFirstCard(int playerId)
        {
            Card takenCard = Round.TopOfDiscardPile;

            return Record(Round.TakeFirstCard(playerId), RoundMoveKind.DrewFromDiscardPile, playerId, takenCard);
        }

        public bool PassFirstCard(int playerId)
        {
            return Record(Round.PassFirstCard(playerId), RoundMoveKind.PassedFirstCard, playerId, null);
        }

        public bool DrawFromStock(int playerId)
        {
            return Record(Round.DrawFromStock(playerId), RoundMoveKind.DrewFromStock, playerId, null);
        }

        public bool DrawFromDiscardPile(int playerId)
        {
            Card takenCard = Round.TopOfDiscardPile;

            return Record(Round.DrawFromDiscardPile(playerId), RoundMoveKind.DrewFromDiscardPile, playerId, takenCard);
        }

        public bool Discard(int playerId, Card card)
        {
            return Record(Round.Discard(playerId, card), RoundMoveKind.Discarded, playerId, card);
        }

        public bool Knock(int playerId, Card discardedCard)
        {
            List<Card> remainingCards = Round.GetHand(playerId).Where(card => !card.Equals(discardedCard)).ToList();
            bool isAccepted = Round.Knock(playerId, discardedCard, MeldFinder.FindBestMelds(remainingCards));
            if (isAccepted)
            {
                KnockerId = playerId;
                int defenderId = FindOpponent(playerId).Id;
                Round.LayDownDefenderHand(defenderId, MeldFinder.FindBestMelds(Round.GetHand(defenderId).ToList()));
            }

            return Record(isAccepted, RoundMoveKind.Discarded, playerId, discardedCard);
        }

        public bool IsWaitingForReconnection(int playerId)
        {
            return _reconnectionTimersByPlayerId.ContainsKey(playerId);
        }

        public void WaitForReconnection(int playerId, TimeSpan reconnectionWindow, Action onWindowExpired)
        {
            StopWaitingForReconnection(playerId);
            _reconnectionTimersByPlayerId[playerId] = new Timer(
                state => onWindowExpired(),
                null,
                reconnectionWindow,
                Timeout.InfiniteTimeSpan);
            PauseTurnTimer();
        }

        public bool StopWaitingForReconnection(int playerId)
        {
            Timer reconnectionTimer;
            bool hasReconnectionTimer = _reconnectionTimersByPlayerId.TryGetValue(playerId, out reconnectionTimer);
            if (hasReconnectionTimer)
            {
                reconnectionTimer.Dispose();
                _reconnectionTimersByPlayerId.Remove(playerId);
                ResumeTurnTimer();
            }

            return hasReconnectionTimer;
        }

        public void StopWaitingForReconnections()
        {
            foreach (Timer reconnectionTimer in _reconnectionTimersByPlayerId.Values)
            {
                reconnectionTimer.Dispose();
            }

            _reconnectionTimersByPlayerId.Clear();
        }

        public void StartTurnTimer(TimeSpan turnTimeLimit, Action onTurnExpired)
        {
            StopTurnTimer();
            int timedTurnNumber = _turnNumber;
            _turnTimeLimit = turnTimeLimit;
            _turnStopwatch.Restart();
            _turnTimer = new Timer(
                state => ExpireTurn(timedTurnNumber, onTurnExpired),
                null,
                turnTimeLimit,
                Timeout.InfiniteTimeSpan);
        }

        // A timer that already fired cannot be called back, so stopping the turn changes its number
        // and that late timer finds another turn when it takes the lock.
        public void StopTurnTimer()
        {
            _turnNumber++;
            if (_turnTimer != null)
            {
                _turnTimer.Dispose();
                _turnTimer = null;
            }
        }

        public void DealNextRound(IList<Card> shuffledDeck)
        {
            Match.DealNextRound(shuffledDeck);
            KnockerId = null;
            Record(RoundMoveKind.Dealt, Round.DealerId, null);
        }

        public IList<Card> FindKnockDiscards(int playerId)
        {
            List<Card> hand = Round.GetHand(playerId).ToList();
            List<Card> discards = new List<Card>();
            if ((Round.CurrentPlayerId == playerId) && (Round.RoundState == RoundState.Discard))
            {
                discards = hand
                    .Where(card => !card.Equals(Round.CardTakenFromDiscardPile))
                    .Where(card => CountDeadwoodWithout(hand, card) <= RoundRules.KnockThreshold)
                    .ToList();
            }

            return discards;
        }

        private static int CountDeadwoodWithout(List<Card> hand, Card discardedCard)
        {
            return MeldFinder.CountDeadwood(hand.Where(card => !card.Equals(discardedCard)).ToList());
        }

        // The time of the turn stands still while the match is paused,
        // so leaving the match and coming back does not give a player more time.
        private void PauseTurnTimer()
        {
            _turnStopwatch.Stop();
            if (_turnTimer != null)
            {
                _turnTimer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            }
        }

        private void ResumeTurnTimer()
        {
            if (!IsPaused && (_turnTimer != null))
            {
                _turnStopwatch.Start();
                _turnTimer.Change(TurnTimeLeft, Timeout.InfiniteTimeSpan);
            }
        }

        // The timer runs on its own thread, so the turn is checked under the lock of the match,
        // where a move that handed over the turn at the last moment has already changed it.
        private void ExpireTurn(int timedTurnNumber, Action onTurnExpired)
        {
            lock (SyncRoot)
            {
                if (timedTurnNumber == _turnNumber)
                {
                    onTurnExpired();
                }
            }
        }

        private bool Record(bool isAccepted, RoundMoveKind move, int playerId, Card card)
        {
            if (isAccepted)
            {
                Record(move, playerId, card);
            }

            return isAccepted;
        }

        private void Record(RoundMoveKind move, int playerId, Card card)
        {
            LastMove = move;
            LastMoverId = playerId;
            LastMoveCard = card;
        }
    }
}
