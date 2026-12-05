using System;
using System.Collections.Generic;
using System.Net.Mail;

using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.SignUp;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.PlayerAccounts
{
    public class PlayerAccount
    {
        public const int EmailMaxLength = 254;

        public const int PasswordHashMaxLength = 255;

        public const int UsernameMaxLength = 20;

        // The password of the form is plain text, so the account keeps only the hash that is received apart.
        public PlayerAccount(SignUpForm signUpForm, string passwordHash, DateTime createdAt)
        {
            if (signUpForm == null)
            {
                throw new ArgumentNullException(nameof(signUpForm));
            }

            ValidateEmail(signUpForm.Email);
            ValidatePasswordHash(passwordHash);
            ValidateUsername(signUpForm.Username);

            Username = signUpForm.Username.Trim();
            Email = NormalizeEmail(signUpForm.Email);
            PasswordHash = passwordHash;
            CreatedAt = createdAt;
            IsEmailVerified = false;
            IsTwoFactorEnabled = false;
        }

        protected PlayerAccount()
        {
        }

        public int PlayerAccountId { get; private set; }
        public string Username { get; private set; }
        public int PublicTag { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? LastLoginAt { get; private set; }
        public bool IsEmailVerified { get; private set; }
        public bool IsTwoFactorEnabled { get; private set; }
        public virtual Entities.PlayerPreferences.PlayerPreferences PlayerPreferences { get; private set; }
        public virtual PlayerProfile PlayerProfile { get; private set; }
        public virtual PlayerStatistics PlayerStatistics { get; private set; }

        public static IList<EmailRequirement> GetUnmetEmailRequirements(string email)
        {
            string text = email ?? string.Empty;
            List<EmailRequirement> unmetRequirements = new List<EmailRequirement>();

            if (string.IsNullOrWhiteSpace(text))
            {
                unmetRequirements.Add(EmailRequirement.Required);
            }
            else if (!EmailHasValidFormat(text.Trim()))
            {
                unmetRequirements.Add(EmailRequirement.ValidFormat);
            }

            if (text.Trim().Length > EmailMaxLength)
            {
                unmetRequirements.Add(EmailRequirement.MaximumLength);
            }

            if (ForbiddenCharacterCommon.ContainsForbiddenCharacters(text))
            {
                unmetRequirements.Add(EmailRequirement.NoForbiddenCharacters);
            }

            return unmetRequirements;
        }

        public static IList<UsernameRequirement> GetUnmetUsernameRequirements(string username)
        {
            string text;

            if (username != null)
            {
                text = username;
            }
            else
            {
                text = string.Empty;
            }

            List<UsernameRequirement> unmetRequirements = new List<UsernameRequirement>();

            if (string.IsNullOrWhiteSpace(text))
            {
                unmetRequirements.Add(UsernameRequirement.Required);
            }

            if (text.Trim().Length > UsernameMaxLength)
            {
                unmetRequirements.Add(UsernameRequirement.MaximumLength);
            }

            if (ForbiddenCharacterCommon.ContainsForbiddenCharacters(text))
            {
                unmetRequirements.Add(UsernameRequirement.NoForbiddenCharacters);
            }

            return unmetRequirements;
        }

        public void ChangeUsername(string username)
        {
            ValidateUsername(username);

            Username = username.Trim();
        }

        public void MarkEmailVerified()
        {
            IsEmailVerified = true;
        }

        public void RegisterLogin(DateTime loggedInAt)
        {
            LastLoginAt = loggedInAt;
        }

        public void ChangePasswordHash(string passwordHash)
        {
            ValidatePasswordHash(passwordHash);

            PasswordHash = passwordHash;
        }

        public void ChangeEmail(string email)
        {
            ValidateEmail(email);

            Email = NormalizeEmail(email);
        }

        public void EnableTwoFactor()
        {
            IsTwoFactorEnabled = true;
        }

        public void DisableTwoFactor()
        {
            IsTwoFactorEnabled = false;
        }

        public static string NormalizeEmail(string email)
        {
            string normalizedEmail = email.Trim().ToLowerInvariant();

            return normalizedEmail;
        }

        private static void ValidateEmail(string email)
        {
            IList<EmailRequirement> unmetRequirements = GetUnmetEmailRequirements(email);

            if (unmetRequirements.Count > 0)
            {
                throw new ArgumentException(
                    "The email does not meet these requirements: " + string.Join(", ", unmetRequirements) + ".",
                    nameof(email));
            }
        }

        private static bool EmailHasValidFormat(string email)
        {
            bool isValid;

            try
            {
                MailAddress parsedAddress = new MailAddress(email);
                isValid = string.Equals(parsedAddress.Address, email, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                isValid = false;
            }

            return isValid;
        }

        private static void ValidatePasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Password hash is required.", nameof(passwordHash));
            }
        }

        private static void ValidateUsername(string username)
        {
            IList<UsernameRequirement> unmetRequirements = GetUnmetUsernameRequirements(username);

            if (unmetRequirements.Count > 0)
            {
                throw new ArgumentException(
                    "The username does not meet these requirements: " + string.Join(", ", unmetRequirements) + ".",
                    nameof(username));
            }
        }
    }
}
