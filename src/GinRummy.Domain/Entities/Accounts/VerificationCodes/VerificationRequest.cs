namespace GinRummy.Domain.Entities.Accounts.VerificationCodes
{
    public class VerificationRequest
    {
        public VerificationRequest(int playerAccountId, VerificationPurpose purpose)
        {
            PlayerAccountId = playerAccountId;
            Purpose = purpose;
        }

        public int PlayerAccountId { get; private set; }

        public VerificationPurpose Purpose { get; private set; }
    }
}
