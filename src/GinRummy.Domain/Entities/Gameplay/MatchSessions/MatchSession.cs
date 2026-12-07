using System;
using System.Collections.Generic;

namespace GinRummy.Domain.Entities.Gameplay.MatchSessions
{
    public class MatchSession
    {
        public const int MatchStateNameMaxLength = 20;

        public MatchSession()
        {
            MatchStateName = MatchState.Waiting.ToString();
            Participants = new List<MatchParticipant>();
        }

        public int MatchSessionId { get; private set; }
        public string MatchStateName { get; private set; }
        public string DeckState { get; private set; }
        public string DiscardPileState { get; private set; }
        public int? CurrentTurn { get; private set; }
        public DateTime? StartedAt { get; private set; }
        public DateTime? EndedAt { get; private set; }
        public ICollection<MatchParticipant> Participants { get; private set; }

        public MatchState MatchState
        {
            get { return (MatchState)Enum.Parse(typeof(MatchState), MatchStateName); }
        }

        public void Start(DateTime startedAt)
        {
            RequireState(MatchState.Waiting);

            MatchStateName = MatchState.InProgress.ToString();
            StartedAt = startedAt;
        }

        public void Pause()
        {
            RequireState(MatchState.InProgress);

            MatchStateName = MatchState.Paused.ToString();
        }

        public void Resume()
        {
            RequireState(MatchState.Paused);

            MatchStateName = MatchState.InProgress.ToString();
        }

        public void Finish(DateTime endedAt)
        {
            if ((MatchState != MatchState.InProgress) && (MatchState != MatchState.Paused))
            {
                throw new InvalidOperationException("Only a match in progress or paused can finish.");
            }

            ValidateEndDate(endedAt);

            MatchStateName = MatchState.Finished.ToString();
            EndedAt = endedAt;
        }

        public void SaveCardState(string deckState, string discardPileState)
        {
            RejectWhenFinished();
            ValidateDeckState(deckState);
            ValidateDiscardPileState(discardPileState);

            DeckState = deckState;
            DiscardPileState = discardPileState;
        }

        public void GiveTurnTo(int matchParticipantId)
        {
            RejectWhenFinished();
            ValidateMatchParticipantId(matchParticipantId);

            CurrentTurn = matchParticipantId;
        }

        private void RequireState(MatchState matchState)
        {
            if (MatchState != matchState)
            {
                throw new InvalidOperationException("The match is not in the " + matchState + " stage.");
            }
        }

        private void RejectWhenFinished()
        {
            if (MatchState == MatchState.Finished)
            {
                throw new InvalidOperationException("The match is already over.");
            }
        }

        private static void ValidateDeckState(string deckState)
        {
            if (string.IsNullOrWhiteSpace(deckState))
            {
                throw new ArgumentException("The deck state of the match session is required.", nameof(deckState));
            }
        }

        private static void ValidateDiscardPileState(string discardPileState)
        {
            if (string.IsNullOrWhiteSpace(discardPileState))
            {
                throw new ArgumentException("The discard pile state of the match session is required.", nameof(discardPileState));
            }
        }

        private void ValidateEndDate(DateTime endedAt)
        {
            if (endedAt < StartedAt)
            {
                throw new ArgumentOutOfRangeException(nameof(endedAt), "A match cannot end before it started.");
            }
        }

        private static void ValidateMatchParticipantId(int matchParticipantId)
        {
            if (matchParticipantId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(matchParticipantId),
                    "The ID of the match participant who receives the turn must be positive.");
            }
        }
    }
}
