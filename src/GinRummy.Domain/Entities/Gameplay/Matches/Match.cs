using System;
using System.Collections.Generic;

using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Domain.Entities.Gameplay.Rounds;

namespace GinRummy.Domain.Entities.Gameplay.Matches
{
    public class Match
    {
        private readonly Dictionary<int, int> _scoresByPlayerId;
        private bool _isCurrentRoundScored;

        public Match(Round firstRound)
        {
            CurrentRound = firstRound ?? throw new ArgumentNullException(nameof(firstRound));
            _scoresByPlayerId = new Dictionary<int, int> { { firstRound.DealerId, 0 }, { firstRound.NonDealerId, 0 } };
        }

        public Match(Round firstRound, IDictionary<int, int> scoresByPlayerId)
        {
            CurrentRound = firstRound ?? throw new ArgumentNullException(nameof(firstRound));
            if (scoresByPlayerId == null)
            {
                throw new ArgumentNullException(nameof(scoresByPlayerId));
            }

            _scoresByPlayerId = new Dictionary<int, int>
            {
                { firstRound.DealerId, FindResumedScore(scoresByPlayerId, firstRound.DealerId) },
                { firstRound.NonDealerId, FindResumedScore(scoresByPlayerId, firstRound.NonDealerId) }
            };
        }

        public Round CurrentRound { get; private set; }
        public int? WinnerId { get; private set; }

        public bool IsOver
        {
            get { return WinnerId.HasValue; }
        }

        public int GetScore(int playerId)
        {
            int score;
            if (!_scoresByPlayerId.TryGetValue(playerId, out score))
            {
                throw new ArgumentException(
                    "The ID of the player does not match either of the two players of the match.", nameof(playerId));
            }

            return score;
        }

        // The server scores and deals on its own after every round, so a call out of order is a defect and not a move of a player.
        public void ScoreFinishedRound()
        {
            if ((CurrentRound.RoundState != RoundState.Finished) || _isCurrentRoundScored)
            {
                throw new InvalidOperationException("Only a finished round that was not scored yet can be scored.");
            }

            _isCurrentRoundScored = true;
            RoundSummary roundSummary = CurrentRound.RoundSummary;
            if (roundSummary.WinnerId.HasValue)
            {
                int winnerId = roundSummary.WinnerId.Value;
                _scoresByPlayerId[winnerId] += roundSummary.Points;
                if (_scoresByPlayerId[winnerId] >= RoundRules.TargetScore)
                {
                    WinnerId = winnerId;
                }
            }
        }

        public void DealNextRound(IList<Card> shuffledDeck)
        {
            if (!_isCurrentRoundScored || IsOver)
            {
                throw new InvalidOperationException("A new round is dealt only after the last one was scored and while the match goes on.");
            }

            CurrentRound = new Round(CurrentRound.NonDealerId, CurrentRound.DealerId, shuffledDeck);
            _isCurrentRoundScored = false;
        }

        private static int FindResumedScore(IDictionary<int, int> scoresByPlayerId, int playerId)
        {
            int score;
            bool isFound = scoresByPlayerId.TryGetValue(playerId, out score);
            bool isBelowTarget = (score >= RoundRules.MinimumScore) && (score < RoundRules.TargetScore) ? true : false;
            if (!isFound || !isBelowTarget)
            {
                throw new ArgumentException("A resumed match needs a score below the target for each player.", nameof(scoresByPlayerId));
            }

            return score;
        }
    }
}
