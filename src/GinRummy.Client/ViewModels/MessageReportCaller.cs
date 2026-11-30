using System;
using System.ServiceModel;
using System.Windows.Input;

using GinRummy.Client.ChatMessageServiceReference;
using GinRummy.Client.LogInServiceReference;
using GinRummy.Client.Mvvm;
using GinRummy.Client.PlayerModerationServiceReference;
using Microsoft.Extensions.Logging;

namespace GinRummy.Client.ViewModels
{
    public class MessageReportCaller : ViewModelBase
    {
        private const string ReportSentKey = "Shared_ReportSent";
        private const string ServiceUnavailableKey = "Error_SysServiceUnavailable";
        private const int GuestPlayerAccountId = 0;

        private readonly LogInOutcome _signedInPlayer;
        private readonly Func<IPlayerModerationService> _playerModerationServiceFactory;
        private readonly ILogger<MessageReportCaller> _logger;
        private string _reportNoticeKey;

        public MessageReportCaller(
            LogInOutcome signedInPlayer,
            Func<IPlayerModerationService> playerModerationServiceFactory,
            ILogger<MessageReportCaller> logger)
        {
            _signedInPlayer = signedInPlayer ?? throw new ArgumentNullException(nameof(signedInPlayer));
            _playerModerationServiceFactory = playerModerationServiceFactory
                ?? throw new ArgumentNullException(nameof(playerModerationServiceFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            DismissReportNoticeCommand = new RelayCommand(() => ReportNoticeKey = null);
        }

        public ICommand DismissReportNoticeCommand { get; private set; }

        public string ReportNoticeKey
        {
            get { return _reportNoticeKey; }
            private set
            {
                _reportNoticeKey = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasReportNotice));
            }
        }

        public bool HasReportNotice
        {
            get { return _reportNoticeKey != null ? true : false; }
        }

        public bool CanReport(PlayerMessage message)
        {
            bool isRegisteredPlayer = _signedInPlayer.PlayerAccountId != GuestPlayerAccountId ? true : false;
            bool isMessageOfAnotherPlayer = (message != null) && (message.PublicTag != _signedInPlayer.PublicTag) ? true : false;

            return isRegisteredPlayer && isMessageOfAnotherPlayer ? true : false;
        }

        public void ReportMessage(PlayerMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            string reportNoticeKey = ServiceUnavailableKey;
            IPlayerModerationService playerModerationService = _playerModerationServiceFactory();
            ICommunicationObject communicationObject = (ICommunicationObject)playerModerationService;
            try
            {
                playerModerationService.ReportMessage(_signedInPlayer.AccessToken, message.MessageId);
                communicationObject.Close();
                reportNoticeKey = ReportSentKey;
            }
            catch (FaultException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The server could not record the report of a message.");
            }
            catch (CommunicationException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The moderation service could not be reached to report a message.");
            }
            catch (TimeoutException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The moderation service timed out while reporting a message.");
            }

            ReportNoticeKey = reportNoticeKey;
        }
    }
}
