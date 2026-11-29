using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.ServiceModel;

using GinRummy.Client.Models;
using GinRummy.Client.Mvvm;
using GinRummy.Client.PlayerProfileServiceReference;
using Microsoft.Extensions.Logging;

namespace GinRummy.Client.ViewModels
{
    public class PlayerProfileViewModel : ViewModelBase
    {
        private readonly PlayerProfile _profile;
        private readonly Func<IPlayerProfileService> _playerProfileServiceFactory;
        private readonly ILogger<PlayerProfileViewModel> _logger;

        // A client is created for every load because a client whose channel failed cannot be opened again.
        public PlayerProfileViewModel(
            PlayerProfile profile,
            Func<IPlayerProfileService> playerProfileServiceFactory,
            ILogger<PlayerProfileViewModel> logger)
        {
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
            _playerProfileServiceFactory = playerProfileServiceFactory
                ?? throw new ArgumentNullException(nameof(playerProfileServiceFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public event EventHandler<ErrorDialogKind> ProfileUnavailable;

        public string Username
        {
            get { return _profile.Username; }
        }

        public int PublicTag
        {
            get { return _profile.PublicTag; }
        }

        public string RankName
        {
            get { return _profile.RankName; }
        }

        public string Bio
        {
            get { return _profile.Bio; }
        }

        public IList<SocialLink> SocialLinks
        {
            get { return _profile.SocialLinks; }
        }

        public byte[] Picture
        {
            get { return _profile.Picture; }
        }

        public int MatchesPlayed
        {
            get { return _profile.MatchesPlayed; }
        }

        public double WinRate
        {
            get { return _profile.WinRate; }
        }

        public int Score
        {
            get { return _profile.Score; }
        }

        public bool IsGuest
        {
            get { return _profile.IsGuest; }
        }

        public bool IsPlayer
        {
            get { return !_profile.IsGuest ? true : false; }
        }

        public bool IsOwnProfile
        {
            get { return _profile.IsOwnProfile; }
        }

        public bool HasSocialLinks
        {
            get { return IsPlayer && (_profile.SocialLinks.Count > 0) ? true : false; }
        }

        public bool HasMatches
        {
            get { return IsPlayer && (_profile.MatchesPlayed > 0) ? true : false; }
        }

        public bool HasNoMatchesYet
        {
            get { return IsPlayer && (_profile.MatchesPlayed == 0) ? true : false; }
        }

        // A guest has no profile on the server, so only the profile of a registered player is read from it (CU-27 FA-04).
        public void LoadProfile(string accessToken)
        {
            if (IsPlayer)
            {
                ReadProfileFromServer(accessToken);
            }
        }

        // Another player wrote the address, so only a web address is opened and nothing else starts on this computer.
        public void OpenSocialLink(SocialLink link)
        {
            Uri address;
            bool isAbsolute = Uri.TryCreate(link.Url, UriKind.Absolute, out address);
            string scheme = isAbsolute ? address.Scheme : string.Empty;
            bool isWebAddress = (scheme == Uri.UriSchemeHttp) || (scheme == Uri.UriSchemeHttps) ? true : false;
            if (!isWebAddress)
            {
                _logger.LogWarning("The social link of {PublicTag} was not opened because it is not a web address.", _profile.PublicTag);
            }
            else
            {
                try
                {
                    Process.Start(address.AbsoluteUri);
                }
                catch (Win32Exception ex)
                {
                    _logger.LogWarning(ex, "No program on this computer could open the social link {Url}.", address.AbsoluteUri);
                }
            }
        }

        // The editor changes the same profile this screen shows, so only the screen needs to be told.
        // The lobby keeps the own profile too, so its avatar is told the same way when the profile screen closes.
        public void RefreshProfile()
        {
            OnPropertyChanged(string.Empty);
        }

        private void ReadProfileFromServer(string accessToken)
        {
            IPlayerProfileService playerProfileService = _playerProfileServiceFactory();
            ICommunicationObject communicationObject = (ICommunicationObject)playerProfileService;
            try
            {
                PlayerProfileDetails details = playerProfileService.GetPlayerProfile(accessToken, _profile.PublicTag);
                if (details != null)
                {
                    _profile.Picture = playerProfileService.GetProfilePicture(accessToken, _profile.PublicTag);
                }

                communicationObject.Close();
                ShowProfile(details);
            }
            catch (FaultException<ServiceFault> ex)
            {
                communicationObject.Abort();
                _logger.LogInformation(
                    ex,
                    "The server refused the profile of player {PublicTag} with the fault {FaultCode}.",
                    _profile.PublicTag,
                    ex.Detail.Code);
                NotifyRefusal(ex.Detail.Code);
            }
            catch (FaultException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The server could not read the profile of player {PublicTag}.", _profile.PublicTag);
                OnProfileUnavailable(ErrorDialogKind.ServiceUnavailable);
            }
            catch (CommunicationException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The profile service could not be reached to read a profile.");
                OnProfileUnavailable(ErrorDialogKind.ConnectionLost);
            }
            catch (TimeoutException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The profile service timed out while reading a profile.");
                OnProfileUnavailable(ErrorDialogKind.ConnectionLost);
            }
        }

        // The server sends no profile when no player has the public tag, because the account was removed.
        private void ShowProfile(PlayerProfileDetails details)
        {
            if (details == null)
            {
                _logger.LogInformation("No player has the public tag {PublicTag} anymore.", _profile.PublicTag);
                _profile.IsRemoved = true;
                OnProfileUnavailable(ErrorDialogKind.DataNotFound);
            }
            else
            {
                ShowDetails(details);
            }
        }

        private void ShowDetails(PlayerProfileDetails details)
        {
            _profile.Username = details.Username;
            _profile.RankName = details.RankName;
            _profile.Bio = details.Bio;
            _profile.SocialLinks = details.SocialLinks
                .Select(link => new SocialLink(link.SocialMediaId, link.PlatformName, link.Url))
                .ToList();
            _profile.MatchesPlayed = details.MatchesPlayed;
            _profile.WinRate = details.WinRate;
            _profile.Score = details.Score;
            OnPropertyChanged(string.Empty);
        }

        private void NotifyRefusal(ServiceFaultCode code)
        {
            ErrorDialogKind kind = ErrorDialogKind.ServiceUnavailable;
            if (code == ServiceFaultCode.SessionExpired)
            {
                kind = ErrorDialogKind.SessionExpired;
            }

            OnProfileUnavailable(kind);
        }

        private void OnProfileUnavailable(ErrorDialogKind kind)
        {
            ProfileUnavailable?.Invoke(this, kind);
        }
    }
}
