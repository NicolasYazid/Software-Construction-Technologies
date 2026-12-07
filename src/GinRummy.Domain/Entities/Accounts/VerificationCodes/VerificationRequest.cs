using System;

namespace GinRummy.Domain.Entities.Accounts.VerificationCodes
{
    public class VerificationRequest
    {
        public VerificationRequest(int playerAccountId, VerificationPurpose purpose)
        {
            ValidatePlayerAccountId(playerAccountId);

            PlayerAccountId = playerAccountId;
            Purpose = purpose;
        }

        public int PlayerAccountId { get; private set; }

        public VerificationPurpose Purpose { get; private set; }

        private static void ValidatePlayerAccountId(int playerAccountId)
        {
            if (playerAccountId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(playerAccountId),
                    "The ID of the player account that requests the verification code must be positive.");
            }
        }
    }
}
