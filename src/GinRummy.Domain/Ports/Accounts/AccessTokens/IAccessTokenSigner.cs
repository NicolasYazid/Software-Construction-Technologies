using System;

using GinRummy.Domain.Entities.Accounts.AccessTokens;

namespace GinRummy.Domain.Ports.Accounts.AccessTokens
{
    public interface IAccessTokenSigner
    {
        AccessToken Sign(AccessTokenOwner owner, DateTime issuedAt, DateTime expiresAt);

        AccessTokenOwner ReadAccessTokenOwner(string token, DateTime moment);
    }
}
