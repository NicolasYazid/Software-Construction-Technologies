using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;

using GinRummy.Client.PlayerProfileServiceReference;
using GinRummy.Client.ViewModels;
using Microsoft.Extensions.Logging;

namespace GinRummy.Client.Services
{
    // Every avatar of a player shares one entry, so its picture is downloaded once and a new picture repaints all of them.
    // The entries are only touched from the screen thread, so the dictionary needs no lock.
    public sealed class ProfilePictureCache
    {
        private readonly Func<IPlayerProfileService> _playerProfileServiceFactory;
        private readonly Func<string> _accessTokenProvider;
        private readonly ILogger<ProfilePictureCache> _logger;
        private readonly Dictionary<int, PlayerPictureViewModel> _picturesByTag;

        public ProfilePictureCache(
            Func<IPlayerProfileService> playerProfileServiceFactory,
            Func<string> accessTokenProvider,
            ILogger<ProfilePictureCache> logger)
        {
            _playerProfileServiceFactory = playerProfileServiceFactory
                ?? throw new ArgumentNullException(nameof(playerProfileServiceFactory));
            _accessTokenProvider = accessTokenProvider ?? throw new ArgumentNullException(nameof(accessTokenProvider));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _picturesByTag = new Dictionary<int, PlayerPictureViewModel>();
        }

        public PlayerPictureViewModel Find(int publicTag)
        {
            PlayerPictureViewModel picture;
            if (!_picturesByTag.TryGetValue(publicTag, out picture))
            {
                picture = new PlayerPictureViewModel();
                _picturesByTag.Add(publicTag, picture);
                Load(publicTag, picture);
            }

            return picture;
        }

        // A picture nobody has shown yet is read the first time it appears, so only the ones already shown are read again.
        public void Refresh(int publicTag)
        {
            PlayerPictureViewModel picture;
            if (_picturesByTag.TryGetValue(publicTag, out picture))
            {
                Load(publicTag, picture);
            }
        }

        // The picture is read away from the screen thread, so a long list of avatars never freezes the client.
        private void Load(int publicTag, PlayerPictureViewModel picture)
        {
            string accessToken = _accessTokenProvider();
            Task.Run(() => ReadPicture(accessToken, publicTag))
                .ContinueWith(readTask => picture.Picture = readTask.Result, TaskScheduler.FromCurrentSynchronizationContext());
        }

        // A picture that cannot be read leaves the default avatar, so a failure is only logged.
        private byte[] ReadPicture(string accessToken, int publicTag)
        {
            byte[] content = Array.Empty<byte>();
            IPlayerProfileService profileService = _playerProfileServiceFactory();
            ICommunicationObject communicationObject = (ICommunicationObject)profileService;
            try
            {
                content = profileService.GetProfilePicture(accessToken, publicTag);
                communicationObject.Close();
            }
            catch (FaultException<ServiceFault> ex)
            {
                communicationObject.Abort();
                _logger.LogWarning(
                    ex,
                    "The server refused the picture of player {PublicTag} with the fault {FaultCode}.",
                    publicTag,
                    ex.Detail.Code);
            }
            catch (FaultException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The server could not read the picture of player {PublicTag}.", publicTag);
            }
            catch (CommunicationException ex)
            {
                communicationObject.Abort();
                _logger.LogWarning(ex, "The profile service could not be reached to read the picture of player {PublicTag}.", publicTag);
            }
            catch (TimeoutException ex)
            {
                communicationObject.Abort();
                _logger.LogWarning(ex, "The profile service timed out while reading the picture of player {PublicTag}.", publicTag);
            }

            return content;
        }
    }
}
