using System;
using System.Windows.Input;

using GinRummy.Client.ChatMessageServiceReference;
using GinRummy.Client.LogInServiceReference;
using GinRummy.Client.Mvvm;
using GinRummy.Client.Services;

namespace GinRummy.Client.ViewModels
{
    public class MessageReportCaller : ViewModelBase
    {
        private const string ReportSentKey = "Shared_ReportSent";
        private const string ServiceUnavailableKey = "Error_SysServiceUnavailable";
        private const int GuestPlayerAccountId = 0;

        private readonly LogInOutcome _signedInPlayer;
        private readonly PlayerModerationConnection _playerModerationConnection;
        private string _reportNoticeKey;

        public MessageReportCaller(LogInOutcome signedInPlayer, PlayerModerationConnection playerModerationConnection)
        {
            _signedInPlayer = signedInPlayer ?? throw new ArgumentNullException(nameof(signedInPlayer));
            _playerModerationConnection = playerModerationConnection
                ?? throw new ArgumentNullException(nameof(playerModerationConnection));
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
            if (_playerModerationConnection.ReportMessage(_signedInPlayer.AccessToken, message.MessageId))
            {
                reportNoticeKey = ReportSentKey;
            }

            ReportNoticeKey = reportNoticeKey;
        }
    }
}
