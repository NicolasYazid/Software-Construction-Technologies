using System;
using System.Windows.Input;

using GinRummy.Client.LogInServiceReference;
using GinRummy.Client.Models;
using GinRummy.Client.Mvvm;
using GinRummy.Client.PlayerModerationServiceReference;
using GinRummy.Client.Services;

namespace GinRummy.Client.ViewModels
{
    public class PlayerModerationViewModel : ViewModelBase
    {
        private const string WarningReceivedKey = "Moderation_WarningNotice";

        private readonly PlayerModerationConnection _playerModerationConnection;
        private readonly LogInOutcome _signedInPlayer;
        private string _warningNoticeKey;
        private string _warningContent;
        private DateTime _warningSentAt;

        public PlayerModerationViewModel(
            PlayerModerationConnection playerModerationConnection,
            MessageReportCaller messageReportCaller,
            LogInOutcome signedInPlayer)
        {
            _playerModerationConnection = playerModerationConnection
                ?? throw new ArgumentNullException(nameof(playerModerationConnection));
            MessageReportCaller = messageReportCaller ?? throw new ArgumentNullException(nameof(messageReportCaller));
            _signedInPlayer = signedInPlayer ?? throw new ArgumentNullException(nameof(signedInPlayer));
            DismissWarningNoticeCommand = new RelayCommand(() => WarningNoticeKey = null);
        }

        public event EventHandler<PlayerModerationEvent> SanctionReceived;

        public event EventHandler<AccountRestriction> AccountBanned;

        public ICommand DismissWarningNoticeCommand { get; private set; }
        public MessageReportCaller MessageReportCaller { get; private set; }

        public string WarningNoticeKey
        {
            get { return _warningNoticeKey; }
            private set
            {
                _warningNoticeKey = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasWarningNotice));
            }
        }

        public bool HasWarningNotice
        {
            get { return _warningNoticeKey != null ? true : false; }
        }

        public string WarningContent
        {
            get { return _warningContent; }
            private set
            {
                _warningContent = value;
                OnPropertyChanged();
            }
        }

        public DateTime WarningSentAt
        {
            get { return _warningSentAt; }
            private set
            {
                _warningSentAt = value;
                OnPropertyChanged();
            }
        }

        public void Start()
        {
            _playerModerationConnection.PlayerModerationEventReceived += HandlePlayerModerationEventReceived;
            _playerModerationConnection.Start(_signedInPlayer.AccessToken);
        }

        public void Stop()
        {
            _playerModerationConnection.PlayerModerationEventReceived -= HandlePlayerModerationEventReceived;
            _playerModerationConnection.Stop();
        }

        private void HandlePlayerModerationEventReceived(object sender, PlayerModerationEvent playerModerationEvent)
        {
            switch (playerModerationEvent.PlayerModerationEventKind)
            {
                case PlayerModerationEventKind.WarningReceived:
                    ShowWarningNotice(playerModerationEvent);
                    break;
                case PlayerModerationEventKind.SanctionReceived:
                    SanctionReceived?.Invoke(this, playerModerationEvent);
                    break;
                case PlayerModerationEventKind.AccountBanned:
                    AccountBanned?.Invoke(
                        this,
                        new AccountRestriction(playerModerationEvent.BanReasonKey, playerModerationEvent.BanMessageKey));
                    break;
                default:
                    break;
            }
        }

        private void ShowWarningNotice(PlayerModerationEvent playerModerationEvent)
        {
            WarningContent = playerModerationEvent.ReportedContent;
            WarningSentAt = playerModerationEvent.MessageSentAt.ToLocalTime();
            WarningNoticeKey = WarningReceivedKey;
        }
    }
}
