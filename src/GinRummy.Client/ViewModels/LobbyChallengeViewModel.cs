using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;

using GinRummy.Client.GameServiceReference;
using GinRummy.Client.LogInServiceReference;
using GinRummy.Client.Mvvm;
using GinRummy.Client.Services;

using ChallengeOutcome = GinRummy.Client.DirectDuelServiceReference.ChallengeOutcome;
using DuelFaultCode = GinRummy.Client.DirectDuelServiceReference.ServiceFaultCode;
using GameFaultCode = GinRummy.Client.GameServiceReference.ServiceFaultCode;

namespace GinRummy.Client.ViewModels
{
    public class LobbyChallengeViewModel : ViewModelBase
    {
        private const string ChallengeDeclinedKey = "LobbyChat_ChallengeDeclined";
        private const string ChallengeUnavailableKey = "LobbyChat_ChallengeUnavailable";
        private const string ChallengeCancelledKey = "LobbyChat_ChallengeCancelled";
        private const string PlayerNotAvailableKey = "LobbyChat_PlayerNotAvailable";
        private const string PlayerNotFoundKey = "Error_DataNotFound";
        private const string OpponentBusyKey = "Error_GameOpponentBusy";
        private const string AccountSuspendedKey = "Error_ModAccountSuspended";
        private const string ChallengeExpiredKey = "Error_GameChallengeExpired";
        private const string CannotChallengeSelfKey = "Error_GameCannotChallengeSelf";
        private const string ConcurrentChallengeKey = "Error_DataConcurrentChallenge";
        private const int SecondsBetweenReconnectionAttempts = 10;

        private static readonly Dictionary<ChallengeOutcome, string> s_outcomeNoticeKeys = new Dictionary<ChallengeOutcome, string>
        {
            { ChallengeOutcome.PlayerNotAvailable, PlayerNotAvailableKey },
            { ChallengeOutcome.PlayerNotFound, PlayerNotFoundKey },
            { ChallengeOutcome.OpponentBusy, OpponentBusyKey },
            { ChallengeOutcome.AccountSuspended, AccountSuspendedKey },
            { ChallengeOutcome.ChallengeExpired, ChallengeExpiredKey },
            { ChallengeOutcome.CannotChallengeSelf, CannotChallengeSelfKey },
            { ChallengeOutcome.ConcurrentChallenge, ConcurrentChallengeKey }
        };

        private readonly DirectDuelConnection _duelConnection;
        private readonly GameConnection _gameConnection;
        private readonly LogInOutcome _signedInPlayer;
        private readonly DispatcherTimer _reconnectionTimer;
        private LobbyPlayerViewModel _challengedPlayer;
        private string _noticeKey;
        private bool _isPlayingMatch;

        public LobbyChallengeViewModel(DirectDuelConnection duelConnection, GameConnection gameConnection, LogInOutcome signedInPlayer)
        {
            _duelConnection = duelConnection ?? throw new ArgumentNullException(nameof(duelConnection));
            _gameConnection = gameConnection ?? throw new ArgumentNullException(nameof(gameConnection));
            _signedInPlayer = signedInPlayer ?? throw new ArgumentNullException(nameof(signedInPlayer));
            ReceivedChallenges = new ObservableCollection<LobbyPlayerViewModel>();
            CancelCommand = new RelayCommand(Cancel);
            AcceptCommand = new RelayCommand(Accept);
            DeclineCommand = new RelayCommand(Decline);
            DismissNoticeCommand = new RelayCommand(() => NoticeKey = null);
            _reconnectionTimer = new DispatcherTimer();
            _reconnectionTimer.Interval = TimeSpan.FromSeconds(SecondsBetweenReconnectionAttempts);
            _reconnectionTimer.Tick += HandleReconnectionTimerTick;
        }

        public event EventHandler<GameTableViewModel> RoundStarted;
        public event EventHandler SessionExpired;

        public ObservableCollection<LobbyPlayerViewModel> ReceivedChallenges { get; private set; }
        public ICommand CancelCommand { get; private set; }
        public ICommand AcceptCommand { get; private set; }
        public ICommand DeclineCommand { get; private set; }
        public ICommand DismissNoticeCommand { get; private set; }

        public LobbyPlayerViewModel ChallengedPlayer
        {
            get { return _challengedPlayer; }
            private set
            {
                _challengedPlayer = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsChallengeSent));
            }
        }

        public bool IsChallengeSent
        {
            get { return _challengedPlayer != null ? true : false; }
        }

        public string NoticeKey
        {
            get { return _noticeKey; }
            private set
            {
                _noticeKey = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasNotice));
            }
        }

        public bool HasNotice
        {
            get { return _noticeKey != null ? true : false; }
        }

        public void Start()
        {
            _duelConnection.ChallengeReceived += HandleChallengeReceived;
            _duelConnection.ChallengeCancelled += HandleChallengeCancelled;
            _duelConnection.ChallengeDeclined += HandleChallengeDeclined;
            _gameConnection.RoundStarted += HandleRoundStarted;
            _duelConnection.ConnectionLost += HandleDuelConnectionLost;
            _gameConnection.ConnectionLost += HandleGameConnectionLost;
            _duelConnection.Start(_signedInPlayer.AccessToken);
            RejoinOrSubscribeToGame();
        }

        public void Stop()
        {
            _duelConnection.Stop();
            _gameConnection.Stop();
            _duelConnection.ChallengeReceived -= HandleChallengeReceived;
            _duelConnection.ChallengeCancelled -= HandleChallengeCancelled;
            _duelConnection.ChallengeDeclined -= HandleChallengeDeclined;
            _gameConnection.RoundStarted -= HandleRoundStarted;
            _gameConnection.RoundChanged -= HandleRejoinedRoundChanged;
            _duelConnection.ConnectionLost -= HandleDuelConnectionLost;
            _gameConnection.ConnectionLost -= HandleGameConnectionLost;
            _reconnectionTimer.Stop();
        }

        public void LeaveMatch()
        {
            _isPlayingMatch = false;
            if (!_duelConnection.IsConnected || !_gameConnection.IsConnected)
            {
                _reconnectionTimer.Start();
            }
        }

        public void Challenge(LobbyPlayerViewModel player)
        {
            ChallengeOutcome? outcome = _duelConnection.Challenge(_signedInPlayer.AccessToken, player.PublicTag, player.GuestSessionId);
            if (outcome == ChallengeOutcome.Done)
            {
                ChallengedPlayer = player;
            }

            ShowOutcome(outcome);
        }

        private void Cancel()
        {
            _duelConnection.Cancel(_signedInPlayer.AccessToken);
            ChallengedPlayer = null;
            NoticeKey = ChallengeCancelledKey;
        }

        private void Accept(object parameter)
        {
            LobbyPlayerViewModel challenger = (LobbyPlayerViewModel)parameter;
            ReceivedChallenges.Remove(challenger);
            ShowOutcome(_duelConnection.Accept(_signedInPlayer.AccessToken, challenger.PublicTag, challenger.GuestSessionId));
        }

        private void Decline(object parameter)
        {
            LobbyPlayerViewModel challenger = (LobbyPlayerViewModel)parameter;
            ReceivedChallenges.Remove(challenger);
            ShowOutcome(_duelConnection.Decline(_signedInPlayer.AccessToken, challenger.PublicTag, challenger.GuestSessionId));
        }

        private void ShowOutcome(ChallengeOutcome? outcome)
        {
            if (outcome.HasValue)
            {
                string noticeKey;
                s_outcomeNoticeKeys.TryGetValue(outcome.Value, out noticeKey);
                NoticeKey = noticeKey;
            }
            else
            {
                ShowRefusal();
            }
        }

        private void ShowRefusal()
        {
            string noticeKey = ChallengeUnavailableKey;
            if (_duelConnection.LastFaultCode == DuelFaultCode.SessionExpired)
            {
                noticeKey = null;
                SessionExpired?.Invoke(this, EventArgs.Empty);
            }

            NoticeKey = noticeKey;
        }

        private void HandleChallengeReceived(object sender, Tuple<string, int?, int?> challenger)
        {
            RemoveReceived(challenger.Item2, challenger.Item3);
            LobbyPlayerViewModel player = new LobbyPlayerViewModel();
            player.Username = challenger.Item1;
            player.PublicTag = challenger.Item2;
            player.GuestSessionId = challenger.Item3;
            player.IsGuest = challenger.Item3.HasValue;
            ReceivedChallenges.Add(player);
        }

        private void HandleChallengeCancelled(object sender, Tuple<int?, int?> challenger)
        {
            RemoveReceived(challenger.Item1, challenger.Item2);
        }

        private void HandleChallengeDeclined(object sender, Tuple<int?, int?> challenged)
        {
            if (IsChallengeSent && IsSamePlayer(_challengedPlayer, challenged.Item1, challenged.Item2))
            {
                ChallengedPlayer = null;
                NoticeKey = ChallengeDeclinedKey;
            }
        }

        private void HandleRoundStarted(object sender, RoundDetails startedRound)
        {
            OpenTable(startedRound);
        }

        // A player who rejoins gets a pending victory instead of a round when the match ended while away,
        // so the first change is ignored once another match has already opened its table.
        private void HandleRejoinedRoundChanged(object sender, RoundDetails round)
        {
            _gameConnection.RoundChanged -= HandleRejoinedRoundChanged;
            if (!_isPlayingMatch)
            {
                OpenTable(round);
            }
        }

        // The server answers a rejoin with a change of the round and not with its start,
        // so the table of a match left behind opens with that first change.
        private void RejoinOrSubscribeToGame()
        {
            if (_gameConnection.Rejoin(_signedInPlayer.AccessToken))
            {
                _gameConnection.RoundChanged += HandleRejoinedRoundChanged;
            }
            else
            {
                _gameConnection.Start(_signedInPlayer.AccessToken);
            }
        }

        private void OpenTable(RoundDetails round)
        {
            _isPlayingMatch = true;
            ChallengedPlayer = null;
            NoticeKey = null;
            GameTableViewModel table = new GameTableViewModel(_gameConnection, _signedInPlayer);
            table.Start(round);
            RoundStarted?.Invoke(this, table);
        }

        private void HandleDuelConnectionLost(object sender, EventArgs e)
        {
            ChallengedPlayer = null;
            _reconnectionTimer.Start();
        }

        private void HandleGameConnectionLost(object sender, EventArgs e)
        {
            if (!_isPlayingMatch)
            {
                _reconnectionTimer.Start();
            }
        }

        private void HandleReconnectionTimerTick(object sender, EventArgs e)
        {
            bool isDuelConnected = TryReconnectDuel();
            bool isGameConnected = TryReconnectGame();
            bool isSessionExpired = IsSessionExpired();
            if (isSessionExpired || (isDuelConnected && isGameConnected))
            {
                _reconnectionTimer.Stop();
            }

            if (isSessionExpired)
            {
                SessionExpired?.Invoke(this, EventArgs.Empty);
            }
        }

        private bool TryReconnectDuel()
        {
            return _duelConnection.IsConnected || _duelConnection.Start(_signedInPlayer.AccessToken) ? true : false;
        }

        private bool TryReconnectGame()
        {
            return _isPlayingMatch || _gameConnection.IsConnected || _gameConnection.Start(_signedInPlayer.AccessToken) ? true : false;
        }

        private bool IsSessionExpired()
        {
            return (_duelConnection.LastFaultCode == DuelFaultCode.SessionExpired)
                || (_gameConnection.LastFaultCode == GameFaultCode.SessionExpired)
                ? true
                : false;
        }

        private void RemoveReceived(int? challengerPublicTag, int? challengerGuestSessionId)
        {
            LobbyPlayerViewModel challenger = ReceivedChallenges.FirstOrDefault(
                candidate => IsSamePlayer(candidate, challengerPublicTag, challengerGuestSessionId));
            if (challenger != null)
            {
                ReceivedChallenges.Remove(challenger);
            }
        }

        // A player with an account has a tag and no guest session, and a guest has the opposite, so the two never match each other.
        private static bool IsSamePlayer(LobbyPlayerViewModel player, int? publicTag, int? guestSessionId)
        {
            return (player.PublicTag == publicTag) && (player.GuestSessionId == guestSessionId) ? true : false;
        }
    }
}
