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

using DomainProfileEditStatus = GinRummy.Domain.Entities.PlayerCustomization.ProfileEditStatus;
using ProfileEditStatus = GinRummy.Contracts.DataContracts.PlayerCustomization.ProfileEditStatus;

namespace GinRummy.Services.Services.PlayerCustomization
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class PlayerProfileService : IPlayerProfileService
    {
        private readonly IPlayerProfilePort _playerProfilePort;
        private readonly IProfileEditPort _profileEditPort;
        private readonly ILogger<PlayerProfileService> _logger;

        public PlayerProfileService(
            IPlayerProfilePort playerProfilePort,
            IProfileEditPort profileEditPort,
            ILogger<PlayerProfileService> logger)
        {
            _playerProfilePort = playerProfilePort ?? throw new ArgumentNullException(nameof(playerProfilePort));
            _profileEditPort = profileEditPort ?? throw new ArgumentNullException(nameof(profileEditPort));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // No profile is returned for a public tag that no player has, so the client can tell the player was removed.
        public PlayerProfileDetails GetPlayerProfile(string accessToken, int publicTag)
        {
            ViewedPlayerProfile viewedProfile = null;
            RunInSession(() => viewedProfile = _playerProfilePort.GetPlayerProfile(accessToken, publicTag));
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
            DomainProfileEditStatus status = DomainProfileEditStatus.Done;
            RunInSession(() => status = _profileEditPort.SaveProfileChanges(accessToken, username, bio));

            return MapStatus(status);
        }

        public byte[] GetProfilePicture(string accessToken, int publicTag)
        {
            byte[] picture = Array.Empty<byte>();
            RunInSession(() => picture = _profileEditPort.GetProfilePicture(accessToken, publicTag));

            return picture;
        }

        public ProfileEditStatus ChangeProfilePicture(string accessToken, byte[] picture)
        {
            DomainProfileEditStatus status = DomainProfileEditStatus.Done;
            RunInSession(() => status = _profileEditPort.ChangeProfilePicture(accessToken, picture));

            return MapStatus(status);
        }

        public void RemoveProfilePicture(string accessToken)
        {
            RunInSession(() => _profileEditPort.RemoveProfilePicture(accessToken));
        }

        public SocialLinkOutcome LinkSocialMedia(string accessToken, string platformName, string url)
        {
            SocialMediaLinkResult result = null;
            RunInSession(() => result = _profileEditPort.LinkSocialMedia(accessToken, platformName, url));
            SocialLinkOutcome outcome = new SocialLinkOutcome { Status = MapStatus(result.Status) };
            if (result.Link != null)
            {
                outcome.Link = PlayerProfileMapper.MapToSocialLinkDetails(result.Link);
            }

            return outcome;
        }

        public void UnlinkSocialMedia(string accessToken, int socialMediaId)
        {
            RunInSession(() => _profileEditPort.UnlinkSocialMedia(accessToken, socialMediaId));
        }

        public ProfileEditStatus ChangeLanguage(string accessToken, string localeCode)
        {
            DomainProfileEditStatus status = DomainProfileEditStatus.Done;
            RunInSession(() => status = _profileEditPort.ChangeLanguage(accessToken, localeCode));

            return MapStatus(status);
        }

        private ProfileEditStatus MapStatus(DomainProfileEditStatus status)
        {
            if (status != DomainProfileEditStatus.Done)
            {
                _logger.LogInformation("A profile change was refused with the status {Status}.", status);
            }

            return (ProfileEditStatus)Enum.Parse(typeof(ProfileEditStatus), status.ToString());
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
