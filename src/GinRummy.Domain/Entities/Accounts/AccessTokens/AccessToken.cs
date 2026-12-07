using System;

namespace GinRummy.Domain.Entities.Accounts.AccessTokens
{
    public class AccessToken
    {
        public AccessToken(string value, DateTime expiresAt)
        {
            ValidateTokenValue(value);

            Value = value;
            ExpiresAt = expiresAt;
        }

        public string Value { get; private set; }
        public DateTime ExpiresAt { get; private set; }

        private static void ValidateTokenValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("The value of the access token is required.", nameof(value));
            }
        }
    }
}
