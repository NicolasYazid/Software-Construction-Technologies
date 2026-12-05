using System;

using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Domain.Entities.Accounts.Credentials;
using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.LogIn;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;
using ContractLogInStatus = GinRummy.Contracts.DataContracts.Authentication.LogInStatus;

namespace GinRummy.Services.Mappers.Authentication
{
    public static class LogInOutcomeMapper
    {
        public static LogInOutcome MapToLogInOutcome(LogInSummary logInSummary)
        {
            LogInOutcome outcome = new LogInOutcome
            {
                Status = MapToLogInStatus(logInSummary),
                IsTwoFactorRequired = logInSummary.IsTwoFactorRequired,
                AccessToken = string.Empty,
                Username = string.Empty,
                LocaleCode = string.Empty,
                BanReasonKey = logInSummary.BanReasonKey ?? string.Empty,
                BanMessageKey = logInSummary.BanMessageKey ?? string.Empty
            };
            bool isSignedIn = (logInSummary.LogInResult == LogInResult.Accepted) && !logInSummary.IsTwoFactorRequired ? true : false;
            if (isSignedIn)
            {
                outcome = MapToSignedInOutcome(logInSummary);
            }

            return outcome;
        }

        // The client receives a single status, so it is the result of the step that stopped the sign-in, if one did.
        public static ContractLogInStatus MapToLogInStatus(LogInSummary logInSummary)
        {
            ContractLogInStatus logInStatus;
            if (logInSummary.ValidateFieldsResult != ValidateFieldsResult.Valid)
            {
                logInStatus = MapByName(logInSummary.ValidateFieldsResult);
            }
            else if (logInSummary.CheckCredentialsResult == CheckCredentialsResult.InvalidCredentials)
            {
                logInStatus = ContractLogInStatus.InvalidCredentials;
            }
            else if (logInSummary.CheckVerificationCodeResult.HasValue
                && (logInSummary.CheckVerificationCodeResult != CheckVerificationCodeResult.Valid))
            {
                logInStatus = MapToRejectedCodeStatus(logInSummary.CheckVerificationCodeResult.Value);
            }
            else if (logInSummary.CheckSendLimitResult == CheckSendLimitResult.ResendLimitReached)
            {
                logInStatus = ContractLogInStatus.ResendLimitReached;
            }
            else
            {
                logInStatus = MapByName(logInSummary.LogInResult.Value);
            }

            return logInStatus;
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
                Username = account.Username,
                PublicTag = account.PublicTag,
                LocaleCode = account.PlayerPreferences.Locale.LocaleCode,
                IsChatFilterEnabled = account.PlayerPreferences.IsChatFilterEnabled
            };

            return outcome;
        }

        private static ContractLogInStatus MapByName(Enum result)
        {
            return (ContractLogInStatus)Enum.Parse(typeof(ContractLogInStatus), result.ToString());
        }

        private static ContractLogInStatus MapToRejectedCodeStatus(CheckVerificationCodeResult checkVerificationCodeResult)
        {
            ContractLogInStatus logInStatus;
            switch (checkVerificationCodeResult)
            {
                case CheckVerificationCodeResult.InvalidFormat:
                    logInStatus = ContractLogInStatus.CodeInvalidFormat;
                    break;
                case CheckVerificationCodeResult.AlreadyUsed:
                    logInStatus = ContractLogInStatus.CodeAlreadyUsed;
                    break;
                case CheckVerificationCodeResult.Expired:
                    logInStatus = ContractLogInStatus.CodeExpired;
                    break;
                case CheckVerificationCodeResult.TooManyAttempts:
                    logInStatus = ContractLogInStatus.CodeTooManyAttempts;
                    break;
                default:
                    logInStatus = ContractLogInStatus.CodeIncorrect;
                    break;
            }

            return logInStatus;
        }
    }
}
