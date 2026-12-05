using System;
using System.Collections.Generic;

using GinRummy.Domain.Entities.Accounts.Credentials;
using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Entities.PlayerPreferences;
using GinRummy.Domain.Ports.Accounts.Credentials;
using GinRummy.Domain.Ports.PlayerPreferences;
using GinRummy.Domain.Shared;

namespace GinRummy.Domain.Entities.Accounts.SignUp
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
        /// <returns>The rejection of the form, or <see cref="SignUpResult.Created"/> when it can create the account.</returns>
        public SignUpResult FindRejection(IUnitOfWork unitOfWork, SignUpForm form)
        {
            if (form == null)
            {
                throw new ArgumentNullException(nameof(form));
            }

            SignUpResult signUpResult;
            if (!TypedFieldValidator.AreTyped(form.Email, form.Username, form.Password))
            {
                signUpResult = SignUpResult.RequiredField;
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(form.Email, form.Username, form.Password))
            {
                signUpResult = SignUpResult.DisallowedCharacters;
            }
            else
            {
                signUpResult = FindFieldRejection(form);
            }

            bool isEmailTaken = (signUpResult == SignUpResult.Created)
                && (unitOfWork.PlayerAccountRepository.FindByEmail(PlayerAccount.NormalizeEmail(form.Email)) != null)
                ? true
                : false;

            return isEmailTaken ? SignUpResult.EmailAlreadyRegistered : signUpResult;
        }

        public PlayerAccount Register(IUnitOfWork unitOfWork, SignUpForm form, string localeCode)
        {
            if (form == null)
            {
                throw new ArgumentNullException(nameof(form));
            }

            Locale locale = ResolveLocale(unitOfWork.LocaleRepository, localeCode);

            string passwordHash = _passwordHasher.HashPassword(new Password(form.Password));
            PlayerAccount newAccount = new PlayerAccount(form, passwordHash, _clock.UtcNow);
            unitOfWork.PlayerAccountRepository.Add(newAccount);

            unitOfWork.PlayerPreferencesRepository.Add(new Entities.PlayerPreferences.PlayerPreferences(newAccount.PlayerAccountId,
                locale.LocaleId));
            unitOfWork.PlayerAccountRepository.AddProfile(new PlayerProfile(newAccount.PlayerAccountId));
            unitOfWork.PlayerAccountRepository.AddStatistics(new PlayerStatistics(newAccount.PlayerAccountId));

            return unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(newAccount.PlayerAccountId);
        }

        // A field made only of blanks passes the check of typed fields, so its own requirements report it as missing.
        private static SignUpResult FindFieldRejection(SignUpForm form)
        {
            IList<EmailRequirement> unmetEmailRequirements = PlayerAccount.GetUnmetEmailRequirements(form.Email);
            IList<UsernameRequirement> unmetUsernameRequirements = PlayerAccount.GetUnmetUsernameRequirements(form.Username);
            SignUpResult signUpResult = SignUpResult.Created;
            if (unmetEmailRequirements.Contains(EmailRequirement.Required)
                || unmetUsernameRequirements.Contains(UsernameRequirement.Required))
            {
                signUpResult = SignUpResult.RequiredField;
            }
            else if (unmetEmailRequirements.Count > 0)
            {
                signUpResult = SignUpResult.InvalidEmailFormat;
            }
            else if (unmetUsernameRequirements.Contains(UsernameRequirement.MaximumLength))
            {
                signUpResult = SignUpResult.FieldTooLong;
            }
            else if (Password.GetUnmetRequirements(form.Password).Count > 0)
            {
                signUpResult = SignUpResult.WeakPassword;
            }

            return signUpResult;
        }

        private static Locale ResolveLocale(ILocaleRepository localeRepository, string localeCode)
        {
            Locale locale = null;
            if (!string.IsNullOrWhiteSpace(localeCode))
            {
                locale = localeRepository.FindByCode(localeCode.Trim());
            }

            return locale
                ?? localeRepository.FindDefault()
                ?? throw new InvalidOperationException("No locale is marked as the default of the system.");
        }
    }
}
