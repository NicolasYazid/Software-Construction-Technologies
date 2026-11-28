using System;
using System.Collections.Generic;

using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Entities.PlayerCareer;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Entities.PlayerPreferences;
using GinRummy.Domain.Ports.Authentication;
using GinRummy.Domain.Ports.PlayerPreferences;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Authentication
{
    public class AccountRegistrar
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IClock _clock;

        public AccountRegistrar(IPasswordHasher passwordHasher, IClock clock)
        {
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        /// <summary>
        /// Finds why a sign-up form cannot create an account.
        /// </summary>
        /// <param name="unitOfWork">The unit of work that looks for an account with the same email.</param>
        /// <param name="form">The form that was sent.</param>
        /// <returns>The rejection of the form, or <see cref="SignUpStatus.Created"/> when it can create the account.</returns>
        public SignUpStatus FindRejection(IUnitOfWork unitOfWork, SignUpForm form)
        {
            if (form == null)
            {
                throw new ArgumentNullException(nameof(form));
            }

            SignUpStatus status;
            if (!TypedFieldValidator.AreTyped(form.Email, form.Username, form.Password))
            {
                status = SignUpStatus.RequiredField;
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(form.Email, form.Username, form.Password))
            {
                status = SignUpStatus.DisallowedCharacters;
            }
            else
            {
                status = FindFieldRejection(form);
            }

            bool isEmailTaken = (status == SignUpStatus.Created)
                && (unitOfWork.PlayerAccounts.FindByEmail(PlayerAccount.NormalizeEmail(form.Email)) != null)
                ? true
                : false;

            return isEmailTaken ? SignUpStatus.EmailAlreadyRegistered : status;
        }

        public PlayerAccount Register(IUnitOfWork unitOfWork, SignUpForm form, string localeCode)
        {
            if (form == null)
            {
                throw new ArgumentNullException(nameof(form));
            }

            string email = PlayerAccount.NormalizeEmail(form.Email);
            Locale locale = ResolveLocale(unitOfWork.Locales, localeCode);

            string passwordHash = _passwordHasher.HashPassword(new Password(form.Password));
            PlayerAccount newAccount = new PlayerAccount(email, passwordHash, _clock.UtcNow);
            unitOfWork.PlayerAccounts.Add(newAccount);

            unitOfWork.PlayerPreferences.Add(new Entities.PlayerPreferences.PlayerPreferences(newAccount.PlayerAccountId, locale.LocaleId));
            unitOfWork.PlayerAccounts.AddProfile(new PlayerProfile(newAccount.PlayerAccountId, form.Username));
            unitOfWork.PlayerAccounts.AddStats(new PlayerStats(newAccount.PlayerAccountId));

            return unitOfWork.PlayerAccounts.FindByPlayerAccountId(newAccount.PlayerAccountId);
        }

        // A field made only of blanks passes the check of typed fields, so its own requirements report it as missing.
        private static SignUpStatus FindFieldRejection(SignUpForm form)
        {
            IList<EmailRequirement> unmetEmailRequirements = PlayerAccount.GetUnmetEmailRequirements(form.Email);
            IList<UsernameRequirement> unmetUsernameRequirements = PlayerProfile.GetUnmetUsernameRequirements(form.Username);
            SignUpStatus status = SignUpStatus.Created;
            if (unmetEmailRequirements.Contains(EmailRequirement.Required)
                || unmetUsernameRequirements.Contains(UsernameRequirement.Required))
            {
                status = SignUpStatus.RequiredField;
            }
            else if (unmetEmailRequirements.Count > 0)
            {
                status = SignUpStatus.InvalidEmailFormat;
            }
            else if (unmetUsernameRequirements.Contains(UsernameRequirement.MaximumLength))
            {
                status = SignUpStatus.FieldTooLong;
            }
            else if (Password.GetUnmetRequirements(form.Password).Count > 0)
            {
                status = SignUpStatus.WeakPassword;
            }

            return status;
        }

        private static Locale ResolveLocale(ILocaleRepository locales, string localeCode)
        {
            Locale locale = null;
            if (!string.IsNullOrWhiteSpace(localeCode))
            {
                locale = locales.FindByCode(localeCode.Trim());
            }

            return locale
                ?? locales.FindDefault()
                ?? throw new InvalidOperationException("No locale is marked as the default of the system.");
        }
    }
}
