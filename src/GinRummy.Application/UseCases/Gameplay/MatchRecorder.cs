using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Application.Ports.Gameplay;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.SocialCommunication;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Gameplay.MatchHistories;
using GinRummy.Domain.Entities.Gameplay.MatchSessions;
using GinRummy.Domain.Entities.Gameplay.Rounds;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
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

        public void RecordRoundSnapshot(ActiveMatch activeMatch)
        {
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                MatchSession matchSession = FindMatchSession(unitOfWork, activeMatch);
                RecordScores(matchSession, activeMatch);
                matchSession.GiveTurnTo(FindParticipant(matchSession, activeMatch.Round.NonDealerId).MatchParticipantId);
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
                    if (IsResumable(matchSession))
                    {
                        snapshots.Add(TakeSnapshot(unitOfWork, matchSession));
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
            MatchOutcome victory = new MatchOutcome(true, PlayerStatistics.PointsPerMatch, endedAt);
            MatchOutcome defeat = new MatchOutcome(false, PlayerStatistics.PointsPerMatch, endedAt);
            unitOfWork.MatchRepository.AddHistory(new MatchHistory(winnerId, loserId, victory));
            unitOfWork.MatchRepository.AddHistory(new MatchHistory(loserId, winnerId, defeat));
            unitOfWork.PlayerAccountRepository.FindStatistics(winnerId).RecordWin();
            unitOfWork.PlayerAccountRepository.FindStatistics(loserId).RecordLoss();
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

            return hasCurrentTurnSeat && (matchSession.Participants.Count == SeatsPerMatch)
                && matchSession.Participants.All(IsResumableSeat)
                ? true
                : false;
        }

        private static bool IsResumableSeat(MatchParticipant participant)
        {
            return participant.PlayerAccountId.HasValue && (participant.Score < RoundRules.TargetScore) ? true : false;
        }

        private static MatchSnapshot TakeSnapshot(IUnitOfWork unitOfWork, MatchSession matchSession)
        {
            MatchParticipant nonDealer = matchSession.Participants.First(
                participant => participant.MatchParticipantId == matchSession.CurrentTurn);
            MatchParticipant dealer = matchSession.Participants.First(participant => participant != nonDealer);
            Dictionary<int, int> scoresByPlayerId = matchSession.Participants.ToDictionary(
                participant => participant.PlayerAccountId.Value,
                participant => participant.Score);

            return new MatchSnapshot(ToDuelPlayer(unitOfWork, dealer), ToDuelPlayer(unitOfWork, nonDealer), scoresByPlayerId);
        }

        private static DuelPlayer ToDuelPlayer(IUnitOfWork unitOfWork, MatchParticipant participant)
        {
            PlayerAccount playerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(participant.PlayerAccountId.Value);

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
