using System;

using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Gameplay.Rounds;

namespace GinRummy.Domain.Entities.Gameplay.MatchSessions
{
    public class MatchParticipant
    {
        private const int InitialScore = 0;

        protected MatchParticipant()
        {
        }

        private MatchParticipant(int matchSessionId)
        {
            MatchSessionId = matchSessionId;
            Score = InitialScore;
        }

        public int MatchParticipantId { get; private set; }

        public int MatchSessionId { get; private set; }

        public int? PlayerAccountId { get; private set; }

        public int? GuestSessionId { get; private set; }

        public string CardsInHand { get; private set; }

        public int Score { get; private set; }

        public virtual PlayerAccount PlayerAccount { get; private set; }

        public virtual GuestSession GuestSession { get; private set; }

        public bool IsGuest
        {
            get { return GuestSessionId.HasValue; }
        }

        public static MatchParticipant ForPlayer(int matchSessionId, int playerAccountId)
        {
            ValidateIdentifier(matchSessionId, nameof(matchSessionId));
            ValidateIdentifier(playerAccountId, nameof(playerAccountId));

            MatchParticipant participant = new MatchParticipant(matchSessionId);
            participant.PlayerAccountId = playerAccountId;

            return participant;
        }

        public static MatchParticipant ForGuest(int matchSessionId, int guestSessionId)
        {
            ValidateIdentifier(matchSessionId, nameof(matchSessionId));
            ValidateIdentifier(guestSessionId, nameof(guestSessionId));

            MatchParticipant participant = new MatchParticipant(matchSessionId);
            participant.GuestSessionId = guestSessionId;

            return participant;
        }

        public void ChangeHand(string cardsInHand)
        {
            if (string.IsNullOrWhiteSpace(cardsInHand))
            {
                throw new ArgumentException("The hand is required.", nameof(cardsInHand));
            }

            CardsInHand = cardsInHand;
        }

        public void RecordScore(int score)
        {
            if (score < RoundRules.MinimumScore)
            {
                throw new ArgumentOutOfRangeException(nameof(score), "The score cannot be negative.");
            }

            Score = score;
        }

        private static void ValidateIdentifier(int identifier, string parameterName)
        {
            if (identifier <= 0)
            {
                throw new ArgumentException("The identifier must be positive.", parameterName);
            }
        }
    }
}
