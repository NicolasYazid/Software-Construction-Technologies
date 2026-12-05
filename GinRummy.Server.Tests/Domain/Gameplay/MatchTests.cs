using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Domain.Entities.Gameplay.Matches;
using GinRummy.Domain.Entities.Gameplay.Melds;
using GinRummy.Domain.Entities.Gameplay.Rounds;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.Gameplay
{
    [TestFixture]
    public class MatchTests
    {
        private const int KnockerId = 1;
        private const int DefenderId = 2;
        private const int PointsOfAKnockAgainstLooseCards = 64;
        private const int KnockerResumedScore = 40;
        private const int DefenderResumedScore = 70;

        [Test]
        public void Test_ScoreFinishedRound_Knock_AddsThePointsToTheWinner()
        {
            Match match = new Match(BuildRoundWithKnockerAsNonDealer());
            KnockAsNonDealer(match.CurrentRound);

            match.ScoreFinishedRound();

            Assert.AreEqual(PointsOfAKnockAgainstLooseCards, match.GetScore(KnockerId));
        }

        [Test]
        public void Test_ScoreFinishedRound_WinnerReachesTheTarget_EndsTheMatchWithThatWinner()
        {
            Match match = new Match(BuildRoundWithKnockerAsNonDealer());
            KnockAsNonDealer(match.CurrentRound);
            match.ScoreFinishedRound();
            match.DealNextRound(BuildDeck(CreateDefenderHand(), CreateKnockerHand()));
            KnockAsDealer(match.CurrentRound);

            match.ScoreFinishedRound();

            Assert.AreEqual(KnockerId, match.WinnerId);
        }

        [Test]
        public void Test_ScoreFinishedRound_VoidRound_LeavesTheScoreAtZero()
        {
            Match match = new Match(new Round(DefenderId, KnockerId, StandardDeck.CreateOrdered()));
            PlayUntilTheStockRunsOut(match.CurrentRound);

            match.ScoreFinishedRound();

            Assert.AreEqual(0, match.GetScore(KnockerId) + match.GetScore(DefenderId));
        }

        [Test]
        public void Test_ScoreFinishedRound_RoundInProgress_ThrowsInvalidOperationException()
        {
            Match match = new Match(new Round(DefenderId, KnockerId, StandardDeck.CreateOrdered()));

            TestDelegate scoreFinishedRound = () => match.ScoreFinishedRound();

            Assert.Throws<InvalidOperationException>(scoreFinishedRound);
        }

        [Test]
        public void Test_DealNextRound_AfterScoring_SwapsTheDealer()
        {
            Match match = new Match(new Round(DefenderId, KnockerId, StandardDeck.CreateOrdered()));
            PlayUntilTheStockRunsOut(match.CurrentRound);
            match.ScoreFinishedRound();

            match.DealNextRound(StandardDeck.CreateOrdered());

            Assert.AreEqual(KnockerId, match.CurrentRound.DealerId);
        }

        [Test]
        public void Test_DealNextRound_RoundNotScored_ThrowsInvalidOperationException()
        {
            Match match = new Match(new Round(DefenderId, KnockerId, StandardDeck.CreateOrdered()));

            TestDelegate dealNextRound = () => match.DealNextRound(StandardDeck.CreateOrdered());

            Assert.Throws<InvalidOperationException>(dealNextRound);
        }

        [Test]
        public void Test_Constructor_ResumedScores_KeepsTheScoreOfEachPlayer()
        {
            Dictionary<int, int> scoresByPlayerId = new Dictionary<int, int>
            {
                { KnockerId, KnockerResumedScore },
                { DefenderId, DefenderResumedScore }
            };

            Match match = new Match(new Round(DefenderId, KnockerId, StandardDeck.CreateOrdered()), scoresByPlayerId);

            Assert.AreEqual(DefenderResumedScore, match.GetScore(DefenderId));
        }

        [Test]
        public void Test_Constructor_ResumedScoreAtTheTarget_ThrowsArgumentException()
        {
            Dictionary<int, int> scoresByPlayerId = new Dictionary<int, int> { { KnockerId, RoundRules.TargetScore }, { DefenderId, 0 } };
            Round round = new Round(DefenderId, KnockerId, StandardDeck.CreateOrdered());

            TestDelegate resumeMatch = () => new Match(round, scoresByPlayerId);

            Assert.Throws<ArgumentException>(resumeMatch);
        }

        [Test]
        public void Test_Constructor_ResumedScoresWithoutAPlayer_ThrowsArgumentException()
        {
            Dictionary<int, int> scoresByPlayerId = new Dictionary<int, int> { { KnockerId, KnockerResumedScore } };
            Round round = new Round(DefenderId, KnockerId, StandardDeck.CreateOrdered());

            TestDelegate resumeMatch = () => new Match(round, scoresByPlayerId);

            Assert.Throws<ArgumentException>(resumeMatch);
        }

        private static Round BuildRoundWithKnockerAsNonDealer()
        {
            return new Round(DefenderId, KnockerId, BuildDeck(CreateKnockerHand(), CreateDefenderHand()));
        }

        private static IList<Card> BuildDeck(IList<Card> nonDealerHand, IList<Card> dealerHand)
        {
            List<Card> deck = new List<Card>();
            for (int index = 0; index < nonDealerHand.Count; index++)
            {
                deck.Add(nonDealerHand[index]);
                deck.Add(dealerHand[index]);
            }

            deck.Add(new Card(CardSuit.Diamonds, RankValues.Two));
            deck.AddRange(StandardDeck.CreateOrdered().Where(card => !deck.Contains(card)));

            return deck;
        }

        private static void KnockAsNonDealer(Round round)
        {
            round.TakeFirstCard(KnockerId);
            Knock(round);
        }

        private static void KnockAsDealer(Round round)
        {
            round.PassFirstCard(DefenderId);
            round.TakeFirstCard(KnockerId);
            Knock(round);
        }

        private static void Knock(Round round)
        {
            List<Card> remainingCards = round.GetHand(KnockerId).Where(card => card.Rank != Card.KingRank).ToList();
            round.Knock(KnockerId, new Card(CardSuit.Diamonds, Card.KingRank), MeldFinder.FindBestMelds(remainingCards));
            round.LayDownDefenderHand(DefenderId, new List<IList<Card>>());
        }

        private static void PlayUntilTheStockRunsOut(Round round)
        {
            round.PassFirstCard(round.CurrentPlayerId);
            round.PassFirstCard(round.CurrentPlayerId);
            while (round.RoundState != RoundState.Finished)
            {
                int playerId = round.CurrentPlayerId;
                round.DrawFromStock(playerId);
                round.Discard(playerId, round.GetHand(playerId).Last());
            }
        }

        private static IList<Card> CreateKnockerHand()
        {
            return new List<Card>
            {
                new Card(CardSuit.Hearts, Card.AceRank),
                new Card(CardSuit.Hearts, RankValues.Two),
                new Card(CardSuit.Hearts, RankValues.Three),
                new Card(CardSuit.Spades, RankValues.Four),
                new Card(CardSuit.Spades, RankValues.Five),
                new Card(CardSuit.Spades, RankValues.Six),
                new Card(CardSuit.Clubs, RankValues.Seven),
                new Card(CardSuit.Clubs, RankValues.Eight),
                new Card(CardSuit.Clubs, RankValues.Nine),
                new Card(CardSuit.Diamonds, Card.KingRank)
            };
        }

        private static IList<Card> CreateDefenderHand()
        {
            return new List<Card>
            {
                new Card(CardSuit.Diamonds, Card.AceRank),
                new Card(CardSuit.Diamonds, RankValues.Three),
                new Card(CardSuit.Diamonds, RankValues.Five),
                new Card(CardSuit.Diamonds, RankValues.Seven),
                new Card(CardSuit.Diamonds, RankValues.Nine),
                new Card(CardSuit.Hearts, RankValues.Five),
                new Card(CardSuit.Hearts, RankValues.Seven),
                new Card(CardSuit.Hearts, RankValues.Nine),
                new Card(CardSuit.Spades, RankValues.Jack),
                new Card(CardSuit.Spades, Card.KingRank)
            };
        }
    }
}
