using System.Collections.Generic;
using System.Linq;

using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Domain.Entities.Gameplay;
using NUnit.Framework;

namespace GinRummy.Server.Tests.Application.Gameplay
{
    [TestFixture]
    public class CardStateJsonTests
    {
        private const int DealerId = 1;
        private const int NonDealerId = 2;
        private const int HandSize = 10;

        [Test]
        public void Test_ReadCards_WrittenHand_ReturnsTheSameCardsInOrder()
        {
            IList<Card> hand = StandardDeck.CreateOrdered().Reverse().Take(HandSize).ToList();
            string json = CardStateJson.WriteCards(hand);

            IList<Card> readHand = CardStateJson.ReadCards(json);

            CollectionAssert.AreEqual(hand, readHand);
        }

        [Test]
        public void Test_ReadDeck_WrittenLayout_KeepsTheDealer()
        {
            string json = CardStateJson.WriteDeck(CreateLayout());

            DeckRecord deck = CardStateJson.ReadDeck(json);

            Assert.AreEqual(DealerId, deck.DealerId);
        }

        [Test]
        public void Test_ReadDeck_WrittenLayout_KeepsTheStockInOrder()
        {
            RoundLayout layout = CreateLayout();
            string json = CardStateJson.WriteDeck(layout);

            DeckRecord deck = CardStateJson.ReadDeck(json);

            CollectionAssert.AreEqual(layout.Stock, CardStateJson.ToCards(deck.Stock));
        }

        private static RoundLayout CreateLayout()
        {
            return new Round(DealerId, NonDealerId, StandardDeck.CreateOrdered()).CopyLayout();
        }
    }
}
