using System;
using System.ServiceModel;

using GinRummy.Application.Ports.PlayerCustomization;
using GinRummy.Application.UseCases.PlayerCustomization;
using GinRummy.Contracts.DataContracts.PlayerCustomization;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.PlayerCustomization;
using GinRummy.Domain;
using GinRummy.Domain.Entities.PlayerCustomization;
using GinRummy.Services.Mappers.PlayerCustomization;
using GinRummy.Services.Services.Shared;
using Microsoft.Extensions.Logging;

using ProfileEditStatus = GinRummy.Contracts.DataContracts.PlayerCustomization.ProfileEditStatus;

namespace GinRummy.Services.Services.PlayerCustomization
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class PlayerProfileService : IPlayerProfileService
    {
        private readonly IViewPlayerProfileUseCase _viewPlayerProfileUseCase;
        private readonly IEditPlayerProfileUseCase _editPlayerProfileUseCase;
        private readonly ILogger<PlayerProfileService> _logger;

        public PlayerProfileService(
            IViewPlayerProfileUseCase viewPlayerProfileUseCase,
            IEditPlayerProfileUseCase editPlayerProfileUseCase,
            ILogger<PlayerProfileService> logger)
        {
            _viewPlayerProfileUseCase = viewPlayerProfileUseCase ?? throw new ArgumentNullException(nameof(viewPlayerProfileUseCase));
            _editPlayerProfileUseCase = editPlayerProfileUseCase ?? throw new ArgumentNullException(nameof(editPlayerProfileUseCase));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // No profile is returned for a public tag that no player has, so the client can tell the player was removed.
        public PlayerProfileDetails GetPlayerProfile(string accessToken, int publicTag)
        {
            ViewedPlayerProfile viewedProfile = null;
            RunInSession(() => viewedProfile = _viewPlayerProfileUseCase.GetPlayerProfile(accessToken, publicTag));
            PlayerProfileDetails details = null;
            if (viewedProfile == null)
            {
                _logger.LogInformation("No player has the public tag {PublicTag}.", publicTag);
            }
            else
            {
                details = PlayerProfileMapper.MapToPlayerProfileDetails(viewedProfile);
            }

            return details;
        }

        public ProfileEditStatus SaveProfileChanges(string accessToken, string username, string bio)
        {
            EditProfileResult editProfileResult = EditProfileResult.Done;
            RunInSession(() => editProfileResult = _editPlayerProfileUseCase.SaveProfileChanges(accessToken, username, bio));

            return MapStatus(editProfileResult);
        }

        public byte[] GetProfilePicture(string accessToken, int publicTag)
        {
            byte[] picture = Array.Empty<byte>();
            RunInSession(() => picture = _editPlayerProfileUseCase.GetProfilePicture(accessToken, publicTag));

            return picture;
        }

        public ProfileEditStatus ChangeProfilePicture(string accessToken, byte[] picture)
        {
            EditProfileResult editProfileResult = EditProfileResult.Done;
            RunInSession(() => editProfileResult = _editPlayerProfileUseCase.ChangeProfilePicture(accessToken, picture));

            return MapStatus(editProfileResult);
        }

        public void RemoveProfilePicture(string accessToken)
        {
            RunInSession(() => _editPlayerProfileUseCase.RemoveProfilePicture(accessToken));
        }

        public SocialLinkOutcome LinkSocialMedia(string accessToken, string platformName, string url)
        {
            LinkSocialMediaSummary linkSocialMediaSummary = null;
            RunInSession(() => linkSocialMediaSummary = _editPlayerProfileUseCase.LinkSocialMedia(accessToken, platformName, url));
            SocialLinkOutcome outcome = new SocialLinkOutcome { Status = MapStatus(linkSocialMediaSummary.EditProfileResult) };
            if (linkSocialMediaSummary.Link != null)
            {
                outcome.Link = PlayerProfileMapper.MapToSocialLinkDetails(linkSocialMediaSummary.Link);
            }

            return outcome;
        }

        public void UnlinkSocialMedia(string accessToken, int socialMediaId)
        {
            RunInSession(() => _editPlayerProfileUseCase.UnlinkSocialMedia(accessToken, socialMediaId));
        }

        public ProfileEditStatus ChangeLanguage(string accessToken, string localeCode)
        {
            EditProfileResult editProfileResult = EditProfileResult.Done;
            RunInSession(() => editProfileResult = _editPlayerProfileUseCase.ChangeLanguage(accessToken, localeCode));

            return MapStatus(editProfileResult);
        }

        private ProfileEditStatus MapStatus(EditProfileResult editProfileResult)
        {
            if (editProfileResult != EditProfileResult.Done)
            {
                _logger.LogInformation("A profile change was refused with the result {EditProfileResult}.", editProfileResult);
            }

            return (ProfileEditStatus)Enum.Parse(typeof(ProfileEditStatus), editProfileResult.ToString());
        }

        private void RunInSession(Action profileCall)
        {
            try
            {
                profileCall();
            }
            catch (InvalidAccessTokenException ex)
            {
                _logger.LogWarning(ex, "A client used the profile service with an access token that is not valid.");
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.SessionExpired);
            }
        }
    }
}
