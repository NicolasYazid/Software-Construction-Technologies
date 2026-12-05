using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.Accounts.AccountChanges;
using GinRummy.Domain.Entities.Accounts.Credentials;
using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.LogIn;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Ports.Accounts.AccessTokens;
using GinRummy.Domain.Ports.Accounts.Credentials;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.PlayerAccounts
{
    public class AccountAccessPolicy
    {
        public const int TokenLifetimeHours = 8;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAccessTokenSigner _tokenSigner;
        private readonly IClock _clock;

        public AccountAccessPolicy(IPasswordHasher passwordHasher, IAccessTokenSigner tokenSigner, IClock clock)
        {
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _tokenSigner = tokenSigner ?? throw new ArgumentNullException(nameof(tokenSigner));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public bool AreCredentialsValid(PlayerAccount account, string password)
        {
            return (account != null) && _passwordHasher.VerifyPassword(password, account.PasswordHash) ? true : false;
        }

        public LogInSummary FindAccessRejection(PlayerAccount account, PermanentBan permanentBan)
        {
            LogInSummary logInSummary = null;
            if (!account.IsEmailVerified)
            {
                logInSummary = LogInSummary.ForRejected(LogInResult.EmailNotVerified);
            }
            else if (permanentBan != null)
            {
                logInSummary = LogInSummary.ForBanned(permanentBan.ReasonKey, permanentBan.MessageKey);
            }

            return logInSummary;
        }

        public AccessToken GrantAccess(PlayerAccount account)
        {
            DateTime signedInAt = _clock.UtcNow;
            DateTime expiresAt = signedInAt.AddHours(TokenLifetimeHours);
            account.RegisterLogin(signedInAt);

            return _tokenSigner.Sign(AccessTokenOwner.OfPlayerAccount(account.PlayerAccountId), signedInAt, expiresAt);
        }

        public ChangeAccountResult FindNewPasswordRejection(PlayerAccount account, string newPassword)
        {
            ChangeAccountResult changeAccountResult = ChangeAccountResult.Done;
            if (Password.GetUnmetRequirements(newPassword).Count > 0)
            {
                changeAccountResult = ChangeAccountResult.WeakPassword;
            }
            else if (_passwordHasher.VerifyPassword(newPassword, account.PasswordHash))
            {
                changeAccountResult = ChangeAccountResult.SamePassword;
            }

            return changeAccountResult;
        }

        public void ReplacePassword(PlayerAccount account, string newPassword)
        {
            account.ChangePasswordHash(_passwordHasher.HashPassword(new Password(newPassword)));
        }

        public GuestSession CreateGuestSession(string temporalDisplayName)
        {
            return new GuestSession(temporalDisplayName, _clock.UtcNow);
        }

        public AccessToken GrantGuestAccess(GuestSession guest)
        {
            DateTime grantedAt = _clock.UtcNow;

            return _tokenSigner.Sign(
                AccessTokenOwner.OfGuestSession(guest.GuestSessionId),
                grantedAt,
                grantedAt.AddHours(TokenLifetimeHours));
        }

        public AccessTokenOwner IdentifyByAccessToken(string accessToken)
        {
            AccessTokenOwner owner = _tokenSigner.ReadAccessTokenOwner(accessToken, _clock.UtcNow);

            return owner;
        }

        public int IdentifyPlayerByAccessToken(string accessToken)
        {
            AccessTokenOwner owner = IdentifyByAccessToken(accessToken);

            if (owner.IsGuest)
            {
                throw new InvalidAccessTokenException("The access token belongs to a guest.");
            }

            return owner.PlayerAccountId.Value;
        }

        public bool IsBanned(PermanentBan permanentBan)
        {
            return permanentBan != null ? true : false;
        }

        public Sanction FindChatRestriction(IEnumerable<Sanction> sanctions)
        {
            DateTime now = _clock.UtcNow;

            return sanctions
                .Where(sanction => sanction.IsActiveAt(now))
                .OrderByDescending(sanction => sanction.EndsAt)
                .FirstOrDefault();
        }
    }
}
