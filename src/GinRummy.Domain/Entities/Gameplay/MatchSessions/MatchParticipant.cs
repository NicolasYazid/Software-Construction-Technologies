using System;

using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Gameplay.Rounds;

namespace GinRummy.Domain.Entities.Gameplay.MatchSessions
{
    public class MatchParticipant
    {
        private const int InitialScore = 0;

        private MatchParticipant()
        {
        }

        private MatchParticipant(int matchSessionId)
        {
            ValidateMatchSessionId(matchSessionId);

            MatchSessionId = matchSessionId;
            Score = InitialScore;
        }

        public int MatchParticipantId { get; private set; }
        public int MatchSessionId { get; private set; }
        public int? PlayerAccountId { get; private set; }
        public int? GuestSessionId { get; private set; }
        public string CardsInHand { get; private set; }
        public int Score { get; private set; }
        public PlayerAccount PlayerAccount { get; private set; }
        public GuestSession GuestSession { get; private set; }

        public bool IsGuest
        {
            get { return GuestSessionId.HasValue; }
        }

        public static MatchParticipant ForPlayer(int matchSessionId, int playerAccountId)
        {
            ValidatePlayerAccountId(playerAccountId);

            MatchParticipant participant = new MatchParticipant(matchSessionId);
            participant.PlayerAccountId = playerAccountId;

            return participant;
        }

        public static MatchParticipant ForGuest(int matchSessionId, int guestSessionId)
        {
            ValidateGuestSessionId(guestSessionId);

            MatchParticipant participant = new MatchParticipant(matchSessionId);
            participant.GuestSessionId = guestSessionId;

            return participant;
        }

        public void ChangeHand(string cardsInHand)
        {
            ValidateCardsInHand(cardsInHand);

            CardsInHand = cardsInHand;
        }

        public void RecordScore(int score)
        {
            ValidateScore(score);

            Score = score;
        }

        private static void ValidateMatchSessionId(int matchSessionId)
        {
            if (matchSessionId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(matchSessionId),
                    "The ID of the match session the participant joins must be positive.");
            }
        }

        private static void ValidatePlayerAccountId(int playerAccountId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account joining as a match participant must be positive.");
            }
        }

        private static void ValidateGuestSessionId(int guestSessionId)
        {
            if (guestSessionId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(guestSessionId),
                    "The ID of the guest session joining as a match participant must be positive.");
            }
        }

        private static void ValidateCardsInHand(string cardsInHand)
        {
            if (string.IsNullOrWhiteSpace(cardsInHand))
            {
                throw new ArgumentException("The cards in hand of the match participant are required.", nameof(cardsInHand));
            }
        }

        private static void ValidateScore(int score)
        {
            if (score < RoundRules.MinimumScore)
            {
                throw new ArgumentOutOfRangeException(nameof(score), "The score of the match participant cannot be negative.");
            }
        }
    }
}
