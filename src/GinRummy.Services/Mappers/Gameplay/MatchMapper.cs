using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.Gameplay;
using GinRummy.Contracts.DataContracts.Gameplay;
using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Domain.Entities.Gameplay.Melds;
using GinRummy.Domain.Entities.Gameplay.Rounds;
using ContractCardSuit = GinRummy.Contracts.DataContracts.Gameplay.CardSuit;
using ContractRoundMoveKind = GinRummy.Contracts.DataContracts.Gameplay.RoundMoveKind;
using ContractRoundOutcome = GinRummy.Contracts.DataContracts.Gameplay.RoundOutcome;
using ContractRoundSummary = GinRummy.Contracts.DataContracts.Gameplay.RoundSummary;
using DomainCardSuit = GinRummy.Domain.Entities.Gameplay.Cards.CardSuit;
using DomainRoundSummary = GinRummy.Domain.Entities.Gameplay.Rounds.RoundSummary;

namespace GinRummy.Services.Mappers.Gameplay
{
    public static class MatchMapper
    {
        public static Card MapToCard(PlayingCard playingCard)
        {
            return new Card(MapByName<DomainCardSuit>(playingCard.Suit), playingCard.Rank);
        }

        public static RoundDetails MapToRoundDetails(ActiveMatch activeMatch, int viewerId)
        {
            Round round = activeMatch.Round;
            DuelPlayer opponent = activeMatch.FindOpponent(viewerId);
            List<Card> hand = round.GetHand(viewerId).ToList();
            RoundDetails details = new RoundDetails
            {
                OpponentName = opponent.Name,
                OpponentPublicTag = opponent.PublicTag,
                IsYourTurn = round.CurrentPlayerId == viewerId,
                Step = MapToRoundStep(round.RoundState),
                Hand = MapToPlayingCards(hand),
                OpponentCardCount = round.GetHand(opponent.Id).Count,
                StockCount = round.StockCount,
                TopOfDiscardPile = MapToPlayingCard(round.TopOfDiscardPile),
                Deadwood = MeldFinder.CountDeadwood(hand),
                Melds = MapToMelds(MeldFinder.FindBestMelds(hand)),
                KnockDiscards = MapToPlayingCards(activeMatch.FindKnockDiscards(viewerId)),
                LastMove = MapByName<ContractRoundMoveKind>(activeMatch.LastMove),
                LastMoverName = activeMatch.FindPlayer(activeMatch.LastMoverId).Name,
                LastMoveCard = MapToPlayingCard(activeMatch.LastMoveCard)
            };

            return details;
        }

        public static ContractRoundSummary MapToRoundSummary(ActiveMatch activeMatch, int viewerId)
        {
            DomainRoundSummary roundSummary = activeMatch.Round.RoundSummary;
            ContractRoundSummary summary = new ContractRoundSummary
            {
                Ending = MapByName<ContractRoundOutcome>(roundSummary.RoundResult),
                Points = roundSummary.Points,
                PlayerScore = activeMatch.Match.GetScore(viewerId),
                OpponentScore = activeMatch.Match.GetScore(activeMatch.FindOpponent(viewerId).Id),
                IsMatchOver = activeMatch.Match.IsOver,
                IsWinner = roundSummary.WinnerId == viewerId,
                WinnerName = FindPlayerName(activeMatch, roundSummary.WinnerId),
                KnockerName = FindPlayerName(activeMatch, activeMatch.KnockerId),
                KnockerMelds = new List<List<PlayingCard>>(),
                KnockerUnmatchedCards = new List<PlayingCard>(),
                DefenderMelds = new List<List<PlayingCard>>(),
                DefenderUnmatchedCards = new List<PlayingCard>()
            };
            if (activeMatch.KnockerId.HasValue)
            {
                AddHandsToSummary(summary, activeMatch);
            }

            return summary;
        }

        private static void AddHandsToSummary(ContractRoundSummary summary, ActiveMatch activeMatch)
        {
            Round round = activeMatch.Round;
            int knockerId = activeMatch.KnockerId.Value;
            List<Card> knockerHand = round.GetHand(knockerId).ToList();
            List<Card> defenderHand = round.GetHand(activeMatch.FindOpponent(knockerId).Id).ToList();
            IList<IList<Card>> knockerMelds = round.CopyKnockerMelds();
            summary.KnockerDeadwood = MeldFinder.CountDeadwood(knockerHand);
            summary.DefenderDeadwood = round.DefenderDeadwood;
            summary.KnockerMelds = MapToMelds(knockerMelds);
            summary.KnockerUnmatchedCards = MapToUnmatchedCards(knockerHand, knockerMelds);
            summary.DefenderMelds = MapToMelds(MeldFinder.FindBestMelds(defenderHand));
            summary.DefenderUnmatchedCards = MapToPlayingCards(round.DefenderUnmatchedCards);
        }

        private static string FindPlayerName(ActiveMatch activeMatch, int? playerId)
        {
            string playerName = null;
            if (playerId.HasValue)
            {
                playerName = activeMatch.FindPlayer(playerId.Value).Name;
            }

            return playerName;
        }

        private static RoundStep MapToRoundStep(RoundState roundState)
        {
            RoundStep step;
            switch (roundState)
            {
                case RoundState.Draw:
                    step = RoundStep.Drawing;
                    break;
                case RoundState.Discard:
                    step = RoundStep.Discarding;
                    break;
                default:
                    step = RoundStep.OfferingFirstCard;
                    break;
            }

            return step;
        }

        private static PlayingCard MapToPlayingCard(Card card)
        {
            PlayingCard playingCard = null;
            if (card != null)
            {
                playingCard = new PlayingCard
                {
                    Suit = MapByName<ContractCardSuit>(card.Suit),
                    Rank = card.Rank
                };
            }

            return playingCard;
        }

        private static List<PlayingCard> MapToPlayingCards(IEnumerable<Card> cards)
        {
            return cards.Select(card => MapToPlayingCard(card)).ToList();
        }

        private static List<List<PlayingCard>> MapToMelds(IList<IList<Card>> melds)
        {
            return melds.Select(meld => MapToPlayingCards(meld)).ToList();
        }

        private static List<PlayingCard> MapToUnmatchedCards(List<Card> hand, IList<IList<Card>> melds)
        {
            List<Card> meldedCards = melds.SelectMany(meld => meld).ToList();

            return MapToPlayingCards(hand.Where(card => !meldedCards.Contains(card)));
        }

        private static TTarget MapByName<TTarget>(object source)
        {
            return (TTarget)Enum.Parse(typeof(TTarget), source.ToString());
        }
    }
}
