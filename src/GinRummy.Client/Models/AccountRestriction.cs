namespace GinRummy.Client.Models
{
    public sealed class AccountRestriction
    {
        public AccountRestriction(string reasonKey, string messageKey)
        {
            ReasonKey = reasonKey;
            MessageKey = messageKey;
        }

        public string ReasonKey { get; private set; }
        public string MessageKey { get; private set; }
    }
}
