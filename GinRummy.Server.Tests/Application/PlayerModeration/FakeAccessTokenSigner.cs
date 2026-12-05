using System;

using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Ports.Accounts.AccessTokens;

namespace GinRummy.Server.Tests.Application.PlayerModeration
{
    public class FakeAccessTokenSigner : IAccessTokenSigner
    {
        private const string SignedTokenValue = "signed-token";

        private readonly AccessTokenOwner _accessTokenOwner;

        public FakeAccessTokenSigner(AccessTokenOwner accessTokenOwner)
        {
            _accessTokenOwner = accessTokenOwner;
        }

        public AccessToken SignedAccessToken { get; private set; }

        public AccessToken Sign(AccessTokenOwner owner, DateTime issuedAt, DateTime expiresAt)
        {
            SignedAccessToken = new AccessToken(SignedTokenValue, expiresAt);

            return SignedAccessToken;
        }

        public AccessTokenOwner ReadAccessTokenOwner(string token, DateTime moment)
        {
            return _accessTokenOwner;
        }
    }
}
