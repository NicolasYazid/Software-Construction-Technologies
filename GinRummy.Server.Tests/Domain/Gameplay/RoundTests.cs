using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.Gameplay;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Domain.Gameplay
{
    [TestFixture]
    public class RoundTests
    {
        private const int NonDealerId = 1;
        private const int DealerId = 2;
        private const int HandsDealt = 2;
        private const int DefenderDeadwood = 66;
        private const int KnockerDeadwood = 2;
        private const int LaidOffTenDeadwood = 10;

        [Test]
        public void Test_Constructor_FullDeck_DealsTheCardsOfAHandToEachPlayer()
        {
            Round round = new Round(DealerId, NonDealerId, StandardDeck.CreateOrdered());

            int dealerCardCount = round.GetHand(DealerId).Count;

            Assert.AreEqual(RoundRules.CardsPerHand, dealerCardCount);
        }

        [Test]
        public void Test_Constructor_FullDeck_LeavesTheRestInTheStock()
        {
            int expectedStockCount = StandardDeck.CardCount - (HandsDealt * RoundRules.CardsPerHand) - 1;

            Round round = new Round(DealerId, NonDealerId, StandardDeck.CreateOrdered());

            Assert.AreEqual(expectedStockCount, round.StockCount);
        }

        [Test]
        public void Test_Constructor_IncompleteDeck_ThrowsArgumentException()
        {
            IList<Card> incompleteDeck = StandardDeck.CreateOrdered().Skip(1).ToList();

            TestDelegate createRound = () => new Round(DealerId, NonDealerId, incompleteDeck);

            Assert.Throws<ArgumentException>(createRound);
        }

        [Test]
        public void Test_TakeFirstCard_NonDealer_AddsTheFaceUpCardToTheHand()
        {
            Card faceUpCard = new Card(CardSuit.Diamonds, RankValues.Two);
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), faceUpCard);

            round.TakeFirstCard(NonDealerId);

            CollectionAssert.Contains(round.GetHand(NonDealerId), faceUpCard);
        }

        [Test]
        public void Test_PassFirstCard_ByBothPlayers_GivesTheTurnToTheNonDealer()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));
            round.PassFirstCard(NonDealerId);

            round.PassFirstCard(DealerId);

            Assert.AreEqual(NonDealerId, round.CurrentPlayerId);
        }

        [Test]
        public void Test_DrawFromDiscardPile_AfterBothPlayersPass_RejectsTheMove()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));
            round.PassFirstCard(NonDealerId);
            round.PassFirstCard(DealerId);

            bool isAccepted = round.DrawFromDiscardPile(NonDealerId);

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_DrawFromStock_DealerAtTheStart_RejectsTheMove()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));

            bool isAccepted = round.DrawFromStock(DealerId);

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_Discard_CardJustTakenFromDiscardPile_RejectsTheMove()
        {
            Card faceUpCard = new Card(CardSuit.Diamonds, RankValues.Two);
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), faceUpCard);
            round.TakeFirstCard(NonDealerId);

            bool isAccepted = round.Discard(NonDealerId, faceUpCard);

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_Discard_CardOfTheOtherPlayer_RejectsTheMove()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));
            round.TakeFirstCard(NonDealerId);

            bool isAccepted = round.Discard(NonDealerId, new Card(CardSuit.Spades, RankValues.Jack));

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_Discard_BeforeDrawing_RejectsTheMove()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));
            round.PassFirstCard(NonDealerId);
            round.PassFirstCard(DealerId);

            bool isAccepted = round.Discard(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank));

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_Discard_AfterDrawing_GivesTheTurnToTheOpponent()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));
            round.PassFirstCard(NonDealerId);
            round.PassFirstCard(DealerId);
            round.DrawFromStock(NonDealerId);

            round.Discard(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank));

            Assert.AreEqual(DealerId, round.CurrentPlayerId);
        }

        [Test]
        public void Test_Discard_WhenTheStockReachesTheCardsToVoid_VoidsTheHand()
        {
            Round round = new Round(DealerId, NonDealerId, StandardDeck.CreateOrdered());
            round.PassFirstCard(NonDealerId);
            round.PassFirstCard(DealerId);
            int turnsBeforeTheLastDraw = round.StockCount - RoundRules.StockCardsToVoid - 1;
            for (int turn = 0; turn < turnsBeforeTheLastDraw; turn++)
            {
                DrawAndDiscardTheDrawnCard(round);
            }
            round.DrawFromStock(round.CurrentPlayerId);

            round.Discard(round.CurrentPlayerId, round.GetHand(round.CurrentPlayerId).Last());

            Assert.AreEqual(RoundResult.Void, round.RoundSummary.RoundResult);
        }

        [Test]
        public void Test_Knock_DeadwoodAboveThreshold_RejectsTheMove()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Jack));
            round.TakeFirstCard(NonDealerId);
            IList<IList<Card>> melds = new List<IList<Card>> { CreateSpadesRun(), CreateClubsRun() };

            bool isAccepted = round.Knock(NonDealerId, new Card(CardSuit.Hearts, Card.AceRank), melds);

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_Knock_GroupThatIsNotAMeld_RejectsTheMove()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));
            round.TakeFirstCard(NonDealerId);
            IList<Card> notAMeld = new List<Card>
            {
                new Card(CardSuit.Hearts, Card.AceRank),
                new Card(CardSuit.Hearts, RankValues.Two),
                new Card(CardSuit.Spades, RankValues.Four)
            };
            IList<IList<Card>> melds = new List<IList<Card>> { notAMeld };

            bool isAccepted = round.Knock(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank), melds);

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_LayDownDefenderHand_KnockerWithLessDeadwood_ScoresTheDifference()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), new Card(CardSuit.Diamonds, RankValues.Two));
            round.TakeFirstCard(NonDealerId);
            round.Knock(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank), CreateKnockerMelds());

            RoundSummary roundSummary = round.LayDownDefenderHand(DealerId, new List<IList<Card>>());

            Assert.AreEqual(DefenderDeadwood - KnockerDeadwood, roundSummary.Points);
        }

        [Test]
        public void Test_LayDownDefenderHand_KnockWithoutUnmatchedCards_AddsTheGinBonus()
        {
            Card tenOfClubs = new Card(CardSuit.Clubs, RankValues.Ten);
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHand(), tenOfClubs);
            round.TakeFirstCard(NonDealerId);
            IList<Card> longClubsRun = CreateClubsRun();
            longClubsRun.Add(tenOfClubs);
            IList<IList<Card>> melds = new List<IList<Card>> { CreateHeartsRun(), CreateSpadesRun(), longClubsRun };
            round.Knock(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank), melds);

            RoundSummary roundSummary = round.LayDownDefenderHand(DealerId, new List<IList<Card>>());

            Assert.AreEqual(DefenderDeadwood + RoundRules.GinBonus, roundSummary.Points);
        }

        [Test]
        public void Test_LayDownDefenderHand_DefenderWithLessDeadwood_IsUndercut()
        {
            Round round = StartRound(CreateKnockerHand(), CreateDefenderHandOfSets(), new Card(CardSuit.Diamonds, RankValues.Nine));
            round.TakeFirstCard(NonDealerId);
            round.Knock(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank), CreateKnockerMelds());

            RoundSummary roundSummary = round.LayDownDefenderHand(DealerId, CreateDefenderSets());

            Assert.AreEqual(RoundResult.Undercut, roundSummary.RoundResult);
        }

        [Test]
        public void Test_LayDownDefenderHand_CardThatFitsAKnockerMeld_IsLaidOff()
        {
            IList<Card> defenderHand = CreateDefenderHand();
            defenderHand[defenderHand.Count - 1] = new Card(CardSuit.Clubs, RankValues.Ten);
            Round round = StartRound(CreateKnockerHand(), defenderHand, new Card(CardSuit.Diamonds, RankValues.Two));
            round.TakeFirstCard(NonDealerId);
            round.Knock(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank), CreateKnockerMelds());

            RoundSummary roundSummary = round.LayDownDefenderHand(DealerId, new List<IList<Card>>());

            Assert.AreEqual(DefenderDeadwood - LaidOffTenDeadwood - KnockerDeadwood, roundSummary.Points);
        }

        [Test]
        public void Test_LayDownDefenderHand_CardThatFitsAKnockerMeld_LeavesItOutOfTheDefenderDeadwood()
        {
            IList<Card> defenderHand = CreateDefenderHand();
            defenderHand[defenderHand.Count - 1] = new Card(CardSuit.Clubs, RankValues.Ten);
            Round round = StartRound(CreateKnockerHand(), defenderHand, new Card(CardSuit.Diamonds, RankValues.Two));
            round.TakeFirstCard(NonDealerId);
            round.Knock(NonDealerId, new Card(CardSuit.Diamonds, Card.KingRank), CreateKnockerMelds());

            round.LayDownDefenderHand(DealerId, new List<IList<Card>>());

            Assert.AreEqual(DefenderDeadwood - LaidOffTenDeadwood, round.DefenderDeadwood);
        }

        [Test]
        public void Test_Constructor_CopiedLayout_KeepsTheHandOfEachPlayer()
        {
            Round round = PlayFirstTurn();

            Round restoredRound = new Round(round.CopyLayout());

            CollectionAssert.AreEqual(round.GetHand(DealerId), restoredRound.GetHand(DealerId));
        }

        [Test]
        public void Test_Constructor_CopiedLayout_KeepsTheTopOfTheDiscardPile()
        {
            Round round = PlayFirstTurn();

            Round restoredRound = new Round(round.CopyLayout());

            Assert.AreEqual(round.TopOfDiscardPile, restoredRound.TopOfDiscardPile);
        }

        [Test]
        public void Test_Constructor_CopiedLayout_KeepsThePlayerInTurn()
        {
            Round round = PlayFirstTurn();

            Round restoredRound = new Round(round.CopyLayout());

            Assert.AreEqual(round.CurrentPlayerId, restoredRound.CurrentPlayerId);
        }

        [Test]
        public void Test_DrawFromStock_RestoredRound_DrawsTheSameCard()
        {
            Round round = PlayFirstTurn();
            Round restoredRound = new Round(round.CopyLayout());
            round.DrawFromStock(DealerId);

            restoredRound.DrawFromStock(DealerId);

            Assert.AreEqual(round.GetHand(DealerId).Last(), restoredRound.GetHand(DealerId).Last());
        }

        [Test]
        public void Test_DrawFromDiscardPile_RestoredAfterBothPlayersPassed_RejectsTheMove()
        {
            Round round = new Round(DealerId, NonDealerId, StandardDeck.CreateOrdered());
            round.PassFirstCard(NonDealerId);
            round.PassFirstCard(DealerId);
            Round restoredRound = new Round(round.CopyLayout());

            bool isAccepted = restoredRound.DrawFromDiscardPile(NonDealerId);

            Assert.IsFalse(isAccepted);
        }

        [Test]
        public void Test_Constructor_LayoutWithoutOneCard_ThrowsArgumentException()
        {
            RoundLayout layout = PlayFirstTurn().CopyLayout();
            layout.Stock.Remove(layout.Stock.First());

            TestDelegate restoreRound = () => new Round(layout);

            Assert.Throws<ArgumentException>(restoreRound);
        }

        private static Round PlayFirstTurn()
        {
            Round round = new Round(DealerId, NonDealerId, StandardDeck.CreateOrdered());
            round.PassFirstCard(NonDealerId);
            round.PassFirstCard(DealerId);
            DrawAndDiscardTheDrawnCard(round);

            return round;
        }

        private static Round StartRound(IList<Card> nonDealerHand, IList<Card> dealerHand, Card faceUpCard)
        {
            List<Card> deck = new List<Card>();
            for (int index = 0; index < nonDealerHand.Count; index++)
            {
                deck.Add(nonDealerHand[index]);
                deck.Add(dealerHand[index]);
            }

            deck.Add(faceUpCard);
            List<Card> stock = StandardDeck.CreateOrdered().Where(card => !deck.Contains(card)).ToList();
            deck.AddRange(stock);

            return new Round(DealerId, NonDealerId, deck);
        }

        private static void DrawAndDiscardTheDrawnCard(Round round)
        {
            int playerId = round.CurrentPlayerId;
            round.DrawFromStock(playerId);
            round.Discard(playerId, round.GetHand(playerId).Last());
        }

        private static IList<Card> CreateKnockerHand()
        {
            List<Card> hand = new List<Card>();
            hand.AddRange(CreateHeartsRun());
            hand.AddRange(CreateSpadesRun());
            hand.AddRange(CreateClubsRun());
            hand.Add(new Card(CardSuit.Diamonds, Card.KingRank));

            return hand;
        }

        private static IList<IList<Card>> CreateKnockerMelds()
        {
            return new List<IList<Card>> { CreateHeartsRun(), CreateSpadesRun(), CreateClubsRun() };
        }

        private static IList<Card> CreateHeartsRun()
        {
            return new List<Card>
            {
                new Card(CardSuit.Hearts, Card.AceRank),
                new Card(CardSuit.Hearts, RankValues.Two),
                new Card(CardSuit.Hearts, RankValues.Three)
            };
        }

        private static IList<Card> CreateSpadesRun()
        {
            return new List<Card>
            {
                new Card(CardSuit.Spades, RankValues.Four),
                new Card(CardSuit.Spades, RankValues.Five),
                new Card(CardSuit.Spades, RankValues.Six)
            };
        }

        private static IList<Card> CreateClubsRun()
        {
            return new List<Card>
            {
                new Card(CardSuit.Clubs, RankValues.Seven),
                new Card(CardSuit.Clubs, RankValues.Eight),
                new Card(CardSuit.Clubs, RankValues.Nine)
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

        private static IList<Card> CreateDefenderHandOfSets()
        {
            List<Card> hand = CreateDefenderSets().SelectMany(meld => meld).ToList();
            hand.Add(new Card(CardSuit.Diamonds, RankValues.Two));

            return hand;
        }

        private static IList<IList<Card>> CreateDefenderSets()
        {
            return new List<IList<Card>>
            {
                new List<Card>
                {
                    new Card(CardSuit.Hearts, Card.KingRank),
                    new Card(CardSuit.Spades, Card.KingRank),
                    new Card(CardSuit.Clubs, Card.KingRank)
                },
                new List<Card>
                {
                    new Card(CardSuit.Hearts, RankValues.Jack),
                    new Card(CardSuit.Diamonds, RankValues.Jack),
                    new Card(CardSuit.Clubs, RankValues.Jack)
                },
                new List<Card>
                {
                    new Card(CardSuit.Hearts, RankValues.Queen),
                    new Card(CardSuit.Diamonds, RankValues.Queen),
                    new Card(CardSuit.Clubs, RankValues.Queen)
                }
            };
        }
    }
}
