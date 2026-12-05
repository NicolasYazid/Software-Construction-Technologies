using System;

using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Ports.Accounts.AccessTokens;

namespace GinRummy.Application.UseCases.PlayerModeration
{
    public class BannedAccountTokenSigner : IAccessTokenSigner
    {
        private readonly IAccessTokenSigner _accessTokenSigner;
        private readonly BannedPlayerAccounts _bannedPlayerAccounts;

        public BannedAccountTokenSigner(IAccessTokenSigner accessTokenSigner, BannedPlayerAccounts bannedPlayerAccounts)
        {
            _accessTokenSigner = accessTokenSigner ?? throw new ArgumentNullException(nameof(accessTokenSigner));
            _bannedPlayerAccounts = bannedPlayerAccounts ?? throw new ArgumentNullException(nameof(bannedPlayerAccounts));
        }

        public AccessToken Sign(AccessTokenOwner owner, DateTime issuedAt, DateTime expiresAt)
        {
            return _accessTokenSigner.Sign(owner, issuedAt, expiresAt);
        }

        public AccessTokenOwner ReadAccessTokenOwner(string token, DateTime moment)
        {
            AccessTokenOwner accessTokenOwner = _accessTokenSigner.ReadAccessTokenOwner(token, moment);
            bool isBannedPlayer = !accessTokenOwner.IsGuest
                && _bannedPlayerAccounts.IsBanned(accessTokenOwner.PlayerAccountId.Value)
                ? true
                : false;
            if (isBannedPlayer)
            {
                throw new InvalidAccessTokenException("The access token belongs to a banned account.");
            }

            return accessTokenOwner;
        }
    }
}
