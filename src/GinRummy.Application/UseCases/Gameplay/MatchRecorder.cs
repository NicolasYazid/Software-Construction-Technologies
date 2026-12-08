using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

using GinRummy.Application.Ports.Gameplay;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.SocialCommunication;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Gameplay;
using GinRummy.Domain.Entities.PlayerCareer;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Gameplay
{
    public class MatchRecorder : IMatchRecorder
    {
        private const int SeatsPerMatch = 2;

        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly IClock _clock;
        private readonly ChatHistory _chatHistory;

        public MatchRecorder(Func<IUnitOfWork> unitOfWorkFactory, IClock clock, ChatHistory chatHistory)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _chatHistory = chatHistory ?? throw new ArgumentNullException(nameof(chatHistory));
        }

        // Every turn starts from a saved point, so a server that stops in the middle of a turn only makes that player play it again.
        public void RecordTurn(ActiveMatch activeMatch)
        {
            RoundLayout layout = activeMatch.Round.CopyLayout();
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                MatchSession matchSession = FindMatchSession(unitOfWork, activeMatch);
                RecordScores(matchSession, activeMatch);
                FindParticipant(matchSession, layout.DealerId).ChangeHand(CardStateJson.WriteCards(layout.DealerHand));
                FindParticipant(matchSession, layout.NonDealerId).ChangeHand(CardStateJson.WriteCards(layout.NonDealerHand));
                matchSession.GiveTurnTo(FindParticipant(matchSession, layout.CurrentPlayerId).MatchParticipantId);
                matchSession.SaveCardState(CardStateJson.WriteDeck(layout), CardStateJson.WriteCards(layout.DiscardPile));
                unitOfWork.Commit();
            }
        }

        public void RecordEnd(ActiveMatch activeMatch, int winnerId)
        {
            DuelPlayer loser = activeMatch.FindOpponent(winnerId);
            DateTime endedAt = _clock.UtcNow;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                MatchSession matchSession = FindMatchSession(unitOfWork, activeMatch);
                RecordScores(matchSession, activeMatch);
                matchSession.Finish(endedAt);
                if (!activeMatch.FindPlayer(winnerId).IsGuest && !loser.IsGuest)
                {
                    RecordCareers(unitOfWork, winnerId, loser.Id, endedAt);
                }

                unitOfWork.Commit();
                _chatHistory.RemoveMatchMessages(matchSession.MatchSessionId);
            }
        }

        public void RecordEndWithoutWinner(ActiveMatch activeMatch)
        {
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                MatchSession matchSession = FindMatchSession(unitOfWork, activeMatch);
                matchSession.Finish(_clock.UtcNow);
                unitOfWork.Commit();
                _chatHistory.RemoveMatchMessages(matchSession.MatchSessionId);
            }
        }

        public IList<MatchSnapshot> RecoverInterruptedMatches()
        {
            List<MatchSnapshot> snapshots = new List<MatchSnapshot>();
            DateTime endedAt = _clock.UtcNow;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                foreach (MatchSession matchSession in unitOfWork.MatchRepository.GetActiveMatchSessions())
                {
                    MatchSnapshot snapshot = IsResumable(matchSession) ? TryTakeSnapshot(unitOfWork, matchSession) : null;
                    if (snapshot != null)
                    {
                        snapshots.Add(snapshot);
                    }
                    else
                    {
                        matchSession.Finish(endedAt);
                    }
                }

                unitOfWork.Commit();
            }

            return snapshots;
        }

        // The history and the stats point to accounts on both sides, so a match against a guest counts for neither of them.
        private static void RecordCareers(IUnitOfWork unitOfWork, int winnerId, int loserId, DateTime endedAt)
        {
            MatchOutcome victory = new MatchOutcome(true, PlayerStats.PointsPerMatch, endedAt);
            MatchOutcome defeat = new MatchOutcome(false, PlayerStats.PointsPerMatch, endedAt);
            unitOfWork.MatchRepository.AddHistory(new MatchHistory(winnerId, loserId, victory));
            unitOfWork.MatchRepository.AddHistory(new MatchHistory(loserId, winnerId, defeat));
            unitOfWork.PlayerAccountRepository.FindStats(winnerId).RecordWin();
            unitOfWork.PlayerAccountRepository.FindStats(loserId).RecordLoss();
        }

        private static MatchSession FindMatchSession(IUnitOfWork unitOfWork, ActiveMatch activeMatch)
        {
            DuelPlayer player = activeMatch.Players[0];

            return player.IsGuest
                ? unitOfWork.MatchRepository.FindOpenByGuestSessionId(player.GuestSessionId.Value)
                : unitOfWork.MatchRepository.FindActiveMatchSessionByPlayerAccountId(player.Id);
        }

        private static MatchParticipant FindParticipant(MatchSession matchSession, int playerId)
        {
            return matchSession.Participants.First(participant => ToPlayerId(participant) == playerId);
        }

        private static int ToPlayerId(MatchParticipant participant)
        {
            return DuelPlayer.ToPlayerId(participant.PlayerAccountId, participant.GuestSessionId);
        }

        private static bool IsResumable(MatchSession matchSession)
        {
            bool hasCurrentTurnSeat = matchSession.Participants
                .Any(participant => participant.MatchParticipantId == matchSession.CurrentTurn);
            bool hasSavedRound = matchSession.DeckState != null ? true : false;
            bool hasResumableSeats = (matchSession.Participants.Count == SeatsPerMatch)
                && matchSession.Participants.All(IsResumableSeat)
                ? true
                : false;

            return hasCurrentTurnSeat && hasSavedRound && hasResumableSeats ? true : false;
        }

        private static bool IsResumableSeat(MatchParticipant participant)
        {
            return participant.PlayerAccountId.HasValue && (participant.Score < RoundRules.TargetScore) ? true : false;
        }

        private static MatchSnapshot TryTakeSnapshot(IUnitOfWork unitOfWork, MatchSession matchSession)
        {
            MatchSnapshot snapshot = null;
            try
            {
                snapshot = TakeSnapshot(unitOfWork, matchSession);
            }
            catch (SerializationException)
            {
                // A saved round that cannot be read is closed like any match that cannot resume,
                // so one damaged record does not stop the server from starting.
            }
            catch (ArgumentException)
            {
                // A saved round whose cards do not form a whole deck is closed for the same reason.
            }

            return snapshot;
        }

        private static MatchSnapshot TakeSnapshot(IUnitOfWork unitOfWork, MatchSession matchSession)
        {
            RoundLayout layout = ReadLayout(matchSession);
            Dictionary<int, int> scoresByPlayerId = matchSession.Participants.ToDictionary(
                participant => participant.PlayerAccountId.Value,
                participant => participant.Score);
            Match match = new Match(new Round(layout), scoresByPlayerId);

            return new MatchSnapshot(ToDuelPlayer(unitOfWork, layout.DealerId), ToDuelPlayer(unitOfWork, layout.NonDealerId), match);
        }

        private static RoundLayout ReadLayout(MatchSession matchSession)
        {
            DeckRecord deck = CardStateJson.ReadDeck(matchSession.DeckState);
            MatchParticipant dealer = FindParticipant(matchSession, deck.DealerId);
            MatchParticipant nonDealer = matchSession.Participants.First(participant => participant != dealer);
            MatchParticipant currentPlayer = matchSession.Participants.First(
                participant => participant.MatchParticipantId == matchSession.CurrentTurn);
            RoundLayout layout = new RoundLayout
            {
                DealerId = deck.DealerId,
                NonDealerId = ToPlayerId(nonDealer),
                CurrentPlayerId = ToPlayerId(currentPlayer),
                RoundState = deck.RoundState,
                IsDiscardPileClosed = deck.IsDiscardPileClosed,
                DealerHand = CardStateJson.ReadCards(dealer.CardsInHand),
                NonDealerHand = CardStateJson.ReadCards(nonDealer.CardsInHand),
                Stock = CardStateJson.ToCards(deck.Stock),
                DiscardPile = CardStateJson.ReadCards(matchSession.DiscardPileState)
            };

            return layout;
        }

        private static DuelPlayer ToDuelPlayer(IUnitOfWork unitOfWork, int playerAccountId)
        {
            PlayerAccount playerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);

            return new DuelPlayer(playerAccount.PlayerAccountId, playerAccount.Username, playerAccount.PublicTag);
        }

        private static void RecordScores(MatchSession matchSession, ActiveMatch activeMatch)
        {
            foreach (MatchParticipant participant in matchSession.Participants)
            {
                participant.RecordScore(activeMatch.Match.GetScore(ToPlayerId(participant)));
            }
        }
    }
}
