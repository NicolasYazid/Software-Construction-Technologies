using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;

using GinRummy.Domain.Entities.Gameplay;

namespace GinRummy.Application.UseCases.Gameplay
{
    // Each card is saved as its position in the ordered deck, so a whole hand fits in a short list of numbers.
    public static class CardStateJson
    {
        private static readonly IList<Card> s_orderedDeck = StandardDeck.CreateOrdered();

        public static string WriteCards(IEnumerable<Card> cards)
        {
            return Write(ToPositions(cards));
        }

        public static IList<Card> ReadCards(string json)
        {
            return ToCards(Read<int[]>(json));
        }

        public static string WriteDeck(RoundLayout layout)
        {
            DeckRecord deck = new DeckRecord
            {
                DealerId = layout.DealerId,
                RoundState = layout.RoundState,
                IsDiscardPileClosed = layout.IsDiscardPileClosed,
                Stock = ToPositions(layout.Stock)
            };

            return Write(deck);
        }

        public static DeckRecord ReadDeck(string json)
        {
            return Read<DeckRecord>(json);
        }

        public static IList<Card> ToCards(IEnumerable<int> positions)
        {
            return positions.Select(position => s_orderedDeck[position]).ToList();
        }

        private static int[] ToPositions(IEnumerable<Card> cards)
        {
            return cards.Select(card => s_orderedDeck.IndexOf(card)).ToArray();
        }

        private static string Write<T>(T value)
        {
            string json;
            using (MemoryStream stream = new MemoryStream())
            {
                new DataContractJsonSerializer(typeof(T)).WriteObject(stream, value);
                json = Encoding.UTF8.GetString(stream.ToArray());
            }

            return json;
        }

        private static T Read<T>(string json)
        {
            T value;
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                value = (T)new DataContractJsonSerializer(typeof(T)).ReadObject(stream);
            }

            return value;
        }
    }
}
