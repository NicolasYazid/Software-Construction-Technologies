using System;
using System.Collections.Generic;
using System.Linq;

namespace GinRummy.Domain.Entities.Gameplay
{
    public class Round
    {
        private readonly int _dealerId;
        private readonly int _nonDealerId;
        private readonly Dictionary<int, List<Card>> _hands;
        private readonly Stack<Card> _stock;
        private readonly Stack<Card> _discardPile;
        private bool _isDiscardPileClosed;
        private KnockedHand _knockedHand;

        public Round(int dealerId, int nonDealerId, IList<Card> shuffledDeck)
        {
            if (shuffledDeck == null)
            {
                throw new ArgumentNullException(nameof(shuffledDeck));
            }

            RequireTwoPlayers(dealerId, nonDealerId);
            RequireWholeDeck(shuffledDeck, nameof(shuffledDeck));
            _dealerId = dealerId;
            _nonDealerId = nonDealerId;
            _hands = new Dictionary<int, List<Card>> { { dealerId, new List<Card>() }, { nonDealerId, new List<Card>() } };
            Queue<Card> deck = new Queue<Card>(shuffledDeck);
            Deal(deck);
            _discardPile = new Stack<Card>();
            _discardPile.Push(deck.Dequeue());

            _stock = new Stack<Card>(deck.Reverse());
            CurrentPlayerId = nonDealerId;
            RoundState = RoundState.FirstCardOfferToNonDealer;
        }

        public Round(RoundLayout layout)
        {
            if (layout == null)
            {
                throw new ArgumentNullException(nameof(layout));
            }

            RequireTwoPlayers(layout.DealerId, layout.NonDealerId);
            RequireWholeDeck(
                layout.DealerHand.Concat(layout.NonDealerHand).Concat(layout.Stock).Concat(layout.DiscardPile).ToList(),
                nameof(layout));
            _dealerId = layout.DealerId;
            _nonDealerId = layout.NonDealerId;
            _hands = new Dictionary<int, List<Card>>
            {
                { _dealerId, layout.DealerHand.ToList() },
                { _nonDealerId, layout.NonDealerHand.ToList() }
            };
            _stock = new Stack<Card>(layout.Stock);
            _discardPile = new Stack<Card>(layout.DiscardPile);
            _isDiscardPileClosed = layout.IsDiscardPileClosed;
            CurrentPlayerId = layout.CurrentPlayerId;
            RoundState = layout.RoundState;
        }

        public int DealerId
        {
            get { return _dealerId; }
        }

        public int NonDealerId
        {
            get { return _nonDealerId; }
        }

        public int CurrentPlayerId { get; private set; }
        public RoundState RoundState { get; private set; }
        public RoundSummary RoundSummary { get; private set; }
        public Card CardTakenFromDiscardPile { get; private set; }

        public int DefenderDeadwood
        {
            get { return _knockedHand.DefenderDeadwood; }
        }

        public IReadOnlyList<Card> DefenderUnmatchedCards
        {
            get { return _knockedHand.DefenderUnmatchedCards; }
        }

        public int StockCount
        {
            get { return _stock.Count; }
        }

        public Card TopOfDiscardPile
        {
            get
            {
                Card topCard = null;
                if (_discardPile.Count > 0)
                {
                    topCard = _discardPile.Peek();
                }

                return topCard;
            }
        }

        public IReadOnlyList<Card> GetHand(int playerId)
        {
            return FindHand(playerId).AsReadOnly();
        }

        public RoundLayout CopyLayout()
        {
            RoundLayout layout = new RoundLayout
            {
                DealerId = _dealerId,
                NonDealerId = _nonDealerId,
                CurrentPlayerId = CurrentPlayerId,
                RoundState = RoundState,
                IsDiscardPileClosed = _isDiscardPileClosed,
                DealerHand = _hands[_dealerId].ToList(),
                NonDealerHand = _hands[_nonDealerId].ToList(),
                Stock = _stock.Reverse().ToList(),
                DiscardPile = _discardPile.Reverse().ToList()
            };

            return layout;
        }

        public IList<IList<Card>> CopyKnockerMelds()
        {
            return _knockedHand.CopySortedMelds();
        }

        public bool TakeFirstCard(int playerId)
        {
            bool isAccepted = IsFirstCardOfferedTo(playerId);
            if (isAccepted)
            {
                TakeTopOfDiscardPile(playerId);
            }

            return isAccepted;
        }

        public bool PassFirstCard(int playerId)
        {
            bool isAccepted = IsFirstCardOfferedTo(playerId);
            if (isAccepted && (RoundState == RoundState.FirstCardOfferToNonDealer))
            {
                RoundState = RoundState.FirstCardOfferToDealer;
                CurrentPlayerId = _dealerId;
            }
            else if (isAccepted)
            {
                _isDiscardPileClosed = true;
                RoundState = RoundState.Draw;
                CurrentPlayerId = _nonDealerId;
            }

            return isAccepted;
        }

        public bool DrawFromStock(int playerId)
        {
            bool isAccepted = IsTurnOf(playerId, RoundState.Draw);
            if (isAccepted)
            {
                FindHand(playerId).Add(_stock.Pop());
                CardTakenFromDiscardPile = null;
                _isDiscardPileClosed = false;
                RoundState = RoundState.Discard;
            }

            return isAccepted;
        }

        // When both players pass the face-up card, the hand starts from the stock.
        public bool DrawFromDiscardPile(int playerId)
        {
            bool isAccepted = IsTurnOf(playerId, RoundState.Draw) && !_isDiscardPileClosed ? true : false;
            if (isAccepted)
            {
                TakeTopOfDiscardPile(playerId);
            }

            return isAccepted;
        }

        public bool Discard(int playerId, Card card)
        {
            bool isAccepted = IsTurnOf(playerId, RoundState.Discard) && CanDiscard(FindHand(playerId), card) ? true : false;
            if (isAccepted)
            {
                PutOnDiscardPile(FindHand(playerId), card);
                if (_stock.Count <= RoundRules.StockCardsToVoid)
                {
                    RoundSummary = new RoundSummary(null, 0, RoundResult.Void);
                    RoundState = RoundState.Finished;
                }
                else
                {
                    PassTurn();
                }
            }

            return isAccepted;
        }

        public bool Knock(int playerId, Card discardedCard, IList<IList<Card>> melds)
        {
            if (melds == null)
            {
                throw new ArgumentNullException(nameof(melds));
            }

            bool isAccepted = IsTurnOf(playerId, RoundState.Discard) && CanDiscard(FindHand(playerId), discardedCard) ? true : false;
            if (isAccepted)
            {
                List<Card> hand = FindHand(playerId);
                List<Card> remainingCards = hand.Where(card => !card.Equals(discardedCard)).ToList();
                int deadwood = CountUnmatchedPoints(FindUnmatchedCards(remainingCards, melds));
                isAccepted = AreMeldsOfHand(remainingCards, melds) && (deadwood <= RoundRules.KnockThreshold) ? true : false;
                if (isAccepted)
                {
                    PutOnDiscardPile(hand, discardedCard);
                    _knockedHand = new KnockedHand(playerId, deadwood, melds);
                    RoundState = RoundState.DefenderLayDown;
                    CurrentPlayerId = FindOpponentOf(playerId);
                }
            }

            return isAccepted;
        }

        // The server lays down the defender hand right after the knock, so a wrong call is a defect and not a move of the player.
        public RoundSummary LayDownDefenderHand(int playerId, IList<IList<Card>> melds)
        {
            if (melds == null)
            {
                throw new ArgumentNullException(nameof(melds));
            }

            if (!IsTurnOf(playerId, RoundState.DefenderLayDown) || !AreMeldsOfHand(FindHand(playerId), melds))
            {
                throw new InvalidOperationException("Only the defender lays down, with melds made with the cards of the hand.");
            }

            List<Card> hand = FindHand(playerId);
            RoundSummary = _knockedHand.ResolveDefense(playerId, FindUnmatchedCards(hand, melds));
            RoundState = RoundState.Finished;

            return RoundSummary;
        }

        private void Deal(Queue<Card> deck)
        {
            for (int dealtCount = 0; dealtCount < RoundRules.CardsPerHand; dealtCount++)
            {
                _hands[_nonDealerId].Add(deck.Dequeue());
                _hands[_dealerId].Add(deck.Dequeue());
            }
        }

        private List<Card> FindHand(int playerId)
        {
            List<Card> hand;
            if (!_hands.TryGetValue(playerId, out hand))
            {
                throw new ArgumentException("The player does not take part in this round.", nameof(playerId));
            }

            return hand;
        }

        private int FindOpponentOf(int playerId)
        {
            int opponentId = _dealerId;
            if (playerId == _dealerId)
            {
                opponentId = _nonDealerId;
            }

            return opponentId;
        }

        private bool IsTurnOf(int playerId, RoundState roundState)
        {
            return (playerId == CurrentPlayerId) && (RoundState == roundState) ? true : false;
        }

        private bool IsFirstCardOfferedTo(int playerId)
        {
            bool isOffering = (RoundState == RoundState.FirstCardOfferToNonDealer)
                || (RoundState == RoundState.FirstCardOfferToDealer) ? true : false;

            return isOffering && (playerId == CurrentPlayerId) ? true : false;
        }

        // The card just taken from the discard pile cannot go back to it in the same turn.
        private bool CanDiscard(List<Card> hand, Card card)
        {
            return hand.Contains(card) && !card.Equals(CardTakenFromDiscardPile) ? true : false;
        }

        private static bool AreMeldsOfHand(List<Card> hand, IList<IList<Card>> melds)
        {
            bool isMeldSetValid = melds.All(meld => MeldRules.IsValidMeld(meld));
            if (isMeldSetValid)
            {
                List<Card> meldedCards = melds.SelectMany(meld => meld).ToList();
                bool isEachCardInOneMeld = meldedCards.Distinct().Count() == meldedCards.Count ? true : false;
                isMeldSetValid = isEachCardInOneMeld && meldedCards.All(card => hand.Contains(card)) ? true : false;
            }

            return isMeldSetValid;
        }

        private void TakeTopOfDiscardPile(int playerId)
        {
            CardTakenFromDiscardPile = _discardPile.Pop();
            FindHand(playerId).Add(CardTakenFromDiscardPile);
            RoundState = RoundState.Discard;
        }

        private void PutOnDiscardPile(List<Card> hand, Card card)
        {
            hand.Remove(card);
            _discardPile.Push(card);
        }

        private void PassTurn()
        {
            CurrentPlayerId = FindOpponentOf(CurrentPlayerId);
            CardTakenFromDiscardPile = null;
            RoundState = RoundState.Draw;
        }

        private static List<Card> FindUnmatchedCards(List<Card> hand, IList<IList<Card>> melds)
        {
            List<Card> meldedCards = melds.SelectMany(meld => meld).ToList();

            return hand.Where(card => !meldedCards.Contains(card)).ToList();
        }

        private static int CountUnmatchedPoints(List<Card> unmatchedCards)
        {
            return unmatchedCards.Sum(card => card.DeadwoodValue);
        }

        private static void RequireTwoPlayers(int dealerId, int nonDealerId)
        {
            if (dealerId == nonDealerId)
            {
                throw new ArgumentException("The dealer and the other player must be different.", nameof(nonDealerId));
            }
        }

        private static void RequireWholeDeck(IList<Card> cards, string parameterName)
        {
            if (cards.Distinct().Count() != StandardDeck.CardCount)
            {
                throw new ArgumentException("The deck must have the 52 different cards.", parameterName);
            }
        }
    }
}
