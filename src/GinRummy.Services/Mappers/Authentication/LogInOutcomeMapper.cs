using System;

using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Domain.Entities.Authentication;
using ContractLogInStatus = GinRummy.Contracts.DataContracts.Authentication.LogInStatus;

namespace GinRummy.Services.Mappers.Authentication
{
    public static class LogInOutcomeMapper
    {
        public static LogInOutcome MapToLogInOutcome(LogInSummary logInSummary)
        {
            LogInOutcome outcome = new LogInOutcome
            {
                Status = (ContractLogInStatus)Enum.Parse(typeof(ContractLogInStatus), logInSummary.LogInResult.ToString()),
                IsTwoFactorRequired = logInSummary.IsTwoFactorRequired,
                AccessToken = string.Empty,
                Username = string.Empty,
                LocaleCode = string.Empty,
                SanctionReasonName = logInSummary.SanctionReasonName ?? string.Empty,
                SanctionExpiresAt = logInSummary.SanctionExpiresAt
            };
            bool isSignedIn = (logInSummary.LogInResult == LogInResult.Accepted) && !logInSummary.IsTwoFactorRequired ? true : false;
            if (isSignedIn)
            {
                outcome = MapToSignedInOutcome(logInSummary);
            }

            return outcome;
        }

        public static LogInOutcome MapToGuestOutcome(GuestAccess guestAccess)
        {
            LogInOutcome outcome = new LogInOutcome
            {
                IsTwoFactorRequired = false,
                AccessToken = guestAccess.AccessToken.Value,
                AccessTokenExpiresAt = guestAccess.AccessToken.ExpiresAt,
                Username = guestAccess.Guest.TemporalDisplayName,
                LocaleCode = string.Empty,
                IsChatFilterEnabled = true
            };

            return outcome;
        }

        private static LogInOutcome MapToSignedInOutcome(LogInSummary logInSummary)
        {
            PlayerAccount account = logInSummary.Account;
            LogInOutcome outcome = new LogInOutcome
            {
                IsTwoFactorRequired = false,
                AccessToken = logInSummary.AccessToken.Value,
                AccessTokenExpiresAt = logInSummary.AccessToken.ExpiresAt,
                PlayerAccountId = account.PlayerAccountId,
                Username = account.PlayerProfile.Username,
                PublicTag = account.PlayerProfile.PublicTag,
                LocaleCode = account.PlayerPreferences.Locale.LocaleCode,
                IsChatFilterEnabled = account.PlayerPreferences.IsChatFilterEnabled
            };

            return outcome;
        }
    }
}
