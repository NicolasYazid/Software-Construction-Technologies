using System;
using System.Linq;

using GinRummy.Application.Ports.PlayerCustomization;
using GinRummy.Application.Ports.PlayerPresence;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Domain.Entities.PlayerPreferences;
using GinRummy.Domain.Ports.PlayerCustomization;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.PlayerCustomization
{
    public class EditPlayerProfileUseCase : IEditPlayerProfileUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly IProfilePictureStorage _pictureStorage;
        private readonly IPlayerPresenceAnnouncer _presenceAnnouncer;

        public EditPlayerProfileUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountAccessPolicy accessPolicy,
            IProfilePictureStorage pictureStorage,
            IPlayerPresenceAnnouncer presenceAnnouncer)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _pictureStorage = pictureStorage ?? throw new ArgumentNullException(nameof(pictureStorage));
            _presenceAnnouncer = presenceAnnouncer ?? throw new ArgumentNullException(nameof(presenceAnnouncer));
        }

        // The bio is optional, so only the username has to be typed.
        public EditProfileResult SaveProfileChanges(string accessToken, string username, string bio)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            string typedUsername = (username ?? string.Empty).Trim();
            bool isTooLong = TypedFieldValidator.IsLongerThan(typedUsername, PlayerAccount.UsernameMaxLength)
                || TypedFieldValidator.IsLongerThan(bio, PlayerProfile.BioMaxLength) ? true : false;
            EditProfileResult editProfileResult = FindFieldRejection(
                TypedFieldValidator.AreTyped(typedUsername),
                isTooLong,
                typedUsername,
                bio);
            if (editProfileResult == EditProfileResult.Done)
            {
                PlayerAccount playerAccount;
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    playerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                    playerAccount.ChangeUsername(typedUsername);
                    unitOfWork.PlayerAccountRepository.FindProfile(playerAccountId).ChangeBio(bio);
                    unitOfWork.Commit();
                }

                _presenceAnnouncer.AnnouncePlayerProfileChange(playerAccount.PublicTag, playerAccount.Username);
            }

            return editProfileResult;
        }

        // A guest sees the avatars of the players too, so any valid token may read a picture.
        public byte[] GetProfilePicture(string accessToken, int publicTag)
        {
            _accessPolicy.IdentifyByAccessToken(accessToken);
            string storedPath = null;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                PlayerAccount playerAccount = unitOfWork.PlayerAccountRepository.FindByPublicTag(publicTag);
                if (playerAccount != null)
                {
                    storedPath = unitOfWork.PlayerAccountRepository.FindProfile(playerAccount.PlayerAccountId).ProfilePicture;
                }
            }

            byte[] picture = Array.Empty<byte>();
            if (storedPath != null)
            {
                picture = _pictureStorage.Load(storedPath);
            }

            return picture;
        }

        public EditProfileResult ChangeProfilePicture(string accessToken, byte[] picture)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            string fileExtension = ProfilePictureCommon.FindFileExtension(picture);
            EditProfileResult editProfileResult = EditProfileResult.InvalidImage;
            if (fileExtension != null)
            {
                editProfileResult = EditProfileResult.Done;
                string storedPath = _pictureStorage.Save(playerAccountId, picture, fileExtension);
                string previousPath = UpdateProfilePicture(playerAccountId, profile => profile.ChangeProfilePicture(storedPath));
                if (previousPath != storedPath)
                {
                    DeleteStoredPicture(previousPath);
                }
            }

            return editProfileResult;
        }

        public void RemoveProfilePicture(string accessToken)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            string previousPath = UpdateProfilePicture(playerAccountId, profile => profile.RemoveProfilePicture());
            DeleteStoredPicture(previousPath);
        }

        public LinkSocialMediaSummary LinkSocialMedia(string accessToken, string platformName, string url)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            string typedPlatformName = (platformName ?? string.Empty).Trim();
            string typedUrl = (url ?? string.Empty).Trim();
            bool isTooLong = TypedFieldValidator.IsLongerThan(typedPlatformName, SocialMedia.PlatformNameMaxLength)
                || TypedFieldValidator.IsLongerThan(typedUrl, SocialMedia.UrlMaxLength) ? true : false;
            EditProfileResult editProfileResult = FindFieldRejection(
                TypedFieldValidator.AreTyped(typedPlatformName, typedUrl),
                isTooLong,
                typedPlatformName,
                typedUrl);
            if ((editProfileResult == EditProfileResult.Done) && !SocialMedia.IsPlatformAddress(typedPlatformName, typedUrl))
            {
                editProfileResult = EditProfileResult.InvalidUrl;
            }

            SocialMedia newLink = null;
            if (editProfileResult == EditProfileResult.Done)
            {
                newLink = new SocialMedia(playerAccountId, typedPlatformName, typedUrl);
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    unitOfWork.PlayerAccountRepository.AddSocialMedia(newLink);
                    unitOfWork.Commit();
                }
            }

            return new LinkSocialMediaSummary(editProfileResult, newLink);
        }

        public void UnlinkSocialMedia(string accessToken, int socialMediaId)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                SocialMedia link = unitOfWork.PlayerAccountRepository.FindProfile(playerAccountId).SocialMediaLinks
                    .FirstOrDefault(found => found.SocialMediaId == socialMediaId);
                if (link != null)
                {
                    unitOfWork.PlayerAccountRepository.RemoveSocialMedia(link);
                    unitOfWork.Commit();
                }
            }
        }

        public EditProfileResult ChangeLanguage(string accessToken, string localeCode)
        {
            int playerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            EditProfileResult editProfileResult = EditProfileResult.UnsupportedLocale;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                Locale locale = unitOfWork.LocaleRepository.FindByCode(localeCode);
                if (locale != null)
                {
                    editProfileResult = EditProfileResult.Done;
                    unitOfWork.PlayerPreferencesRepository.FindById(playerAccountId).ChangeLocale(locale.LocaleId);
                    unitOfWork.Commit();
                }
            }

            return editProfileResult;
        }

        private static EditProfileResult FindFieldRejection(bool areRequiredTyped, bool isTooLong, params string[] fieldValues)
        {
            EditProfileResult editProfileResult = EditProfileResult.Done;
            if (!areRequiredTyped)
            {
                editProfileResult = EditProfileResult.RequiredField;
            }
            else if (TypedFieldValidator.HaveForbiddenCharacters(fieldValues))
            {
                editProfileResult = EditProfileResult.DisallowedCharacters;
            }
            else if (isTooLong)
            {
                editProfileResult = EditProfileResult.FieldTooLong;
            }

            return editProfileResult;
        }

        private string UpdateProfilePicture(int playerAccountId, Action<PlayerProfile> pictureChange)
        {
            string previousPath;
            PlayerAccount playerAccount;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                playerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                PlayerProfile profile = unitOfWork.PlayerAccountRepository.FindProfile(playerAccountId);
                previousPath = profile.ProfilePicture;
                pictureChange(profile);
                unitOfWork.Commit();
            }

            _presenceAnnouncer.AnnouncePlayerProfileChange(playerAccount.PublicTag, playerAccount.Username);

            return previousPath;
        }

        private void DeleteStoredPicture(string storedPath)
        {
            if (storedPath != null)
            {
                _pictureStorage.Delete(storedPath);
            }
        }
    }
}
