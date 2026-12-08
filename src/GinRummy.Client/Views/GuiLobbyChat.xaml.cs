using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

using GinRummy.Client.ChatMessageServiceReference;
using GinRummy.Client.Controls;
using GinRummy.Client.Models;
using GinRummy.Client.PlayerModerationServiceReference;
using GinRummy.Client.Services;
using GinRummy.Client.ViewModels;

namespace GinRummy.Client.Views
{
    public partial class GuiLobbyChat : GuiWindowBase
    {
        private readonly LobbyChatViewModel _viewModel;
        private readonly LobbyChallengeViewModel _challengeViewModel;
        private readonly PlayerProfile _ownProfile;
        private readonly PlayerProfileViewModel _ownProfileViewModel;
        private readonly FriendshipConnection _friendshipConnection;
        private readonly LobbyFriendshipViewModel _friendshipViewModel;
        private readonly LobbyFriendChatViewModel _friendChatViewModel;
        private readonly PlayerModerationViewModel _playerModerationViewModel;
        private readonly MessageReportCaller _messageReportCaller;
        private LobbyPlayerViewModel _friendToRemove;
        private PlayerMessage _messageToReport;

        public GuiLobbyChat()
        {
            InitializeComponent();
            _viewModel = ((App)Application.Current).CreateLobbyChatViewModel();
            _viewModel.PresenceUnavailable += HandlePresenceUnavailable;
            _viewModel.ChatEntries.CollectionChanged += HandleChatEntriesChanged;
            DataContext = _viewModel;
            _challengeViewModel = ((App)Application.Current).CreateLobbyChallengeViewModel();
            _challengeViewModel.RoundStarted += HandleRoundStarted;
            _challengeViewModel.SessionExpired += HandleSessionExpired;
            pnlChallenges.DataContext = _challengeViewModel;
            _friendshipConnection = ((App)Application.Current).CreateFriendshipConnection();
            _friendshipViewModel = ((App)Application.Current).CreateLobbyFriendshipViewModel(_friendshipConnection);
            pnlFriendshipNotice.DataContext = _friendshipViewModel;
            _friendshipViewModel.FriendshipCreated += HandleFriendshipCreated;
            _friendshipViewModel.FriendRequestDeclined += HandleFriendRequestDeclined;
            _friendshipViewModel.FriendRemoved += HandleFriendRemoved;
            _friendshipViewModel.FriendRequestReceived += HandleFriendRequestReceived;
            _friendshipViewModel.SessionExpired += HandleSessionExpired;
            _friendChatViewModel = _viewModel.FriendChat;
            _friendChatViewModel.OpenConversationChanged += HandleOpenConversationChanged;
            pnlFriendChat.DataContext = _friendChatViewModel;
            _playerModerationViewModel = ((App)Application.Current).CreatePlayerModerationViewModel();
            _playerModerationViewModel.SanctionReceived += HandleSanctionReceived;
            _playerModerationViewModel.AccountBanned += HandleAccountBanned;
            pnlWarningNotice.DataContext = _playerModerationViewModel;
            _messageReportCaller = _playerModerationViewModel.MessageReportCaller;
            pnlReportNotice.DataContext = _messageReportCaller;

            _ownProfile = _viewModel.GetOwnProfile();
            _ownProfileViewModel = ((App)Application.Current).CreatePlayerProfileViewModel(_ownProfile);
            imgMyProfilePicture.DataContext = _ownProfileViewModel;
            Loaded += HandleScreenLoaded;
            Closed += HandleScreenClosed;
        }

        private void HandleScreenLoaded(object sender, RoutedEventArgs e)
        {
            ScrollToLatestEntry();
            _viewModel.StartPresence();
            _viewModel.StartChat();
            _challengeViewModel.Start();
            _friendshipViewModel.Start();
            _playerModerationViewModel.Start();
            _ownProfileViewModel.LoadProfile(((App)Application.Current).SignedInPlayer.AccessToken);
        }

        private void HandleChatEntriesChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                ScrollToLatestEntry();
            }
        }

        private void HandlePresenceUnavailable(object sender, EventArgs e)
        {
            ShowModal(new GuiErrorDialog(ErrorDialogKind.ServiceUnavailable));
        }

        private void HandleChallengeClick(object sender, RoutedEventArgs e)
        {
            LobbyPlayerViewModel player = GetMenuPlayer(sender);
            if (player != null)
            {
                _challengeViewModel.Challenge(player);
            }
        }

        private void HandleRoundStarted(object sender, GameTableViewModel table)
        {
            GuiGameTable gameTable = new GuiGameTable(table, _viewModel.MatchChat, _playerModerationViewModel);
            gameTable.Closed += HandleGameTableClosed;
            OpenOver(gameTable);
        }

        private void HandleGameTableClosed(object sender, EventArgs e)
        {
            ((Window)sender).Closed -= HandleGameTableClosed;
            _viewModel.MatchChat.ClearMessages();
            _challengeViewModel.LeaveMatch();
        }

        private void HandleSessionExpired(object sender, EventArgs e)
        {
            GuiErrorDialog errorDialog = new GuiErrorDialog(ErrorDialogKind.SessionExpired);
            errorDialog.Closed += HandleSessionExpiredDialogClosed;
            ShowModal(errorDialog);
        }

        private void HandleSessionExpiredDialogClosed(object sender, EventArgs e)
        {
            Close();
            ((App)Application.Current).ForgetSignedInPlayer();
        }

        private void HandleSanctionReceived(object sender, PlayerModerationEvent playerModerationEvent)
        {
            _viewModel.ApplySanction(playerModerationEvent);
        }

        private void HandleAccountBanned(object sender, AccountRestriction restriction)
        {
            ReturnToMenuWith(AccountRestrictionScreenCommon.CreateScreen(restriction));
            ((App)Application.Current).ForgetSignedInPlayer();
        }

        private void HandleFriendRequestClick(object sender, RoutedEventArgs e)
        {
            LobbyPlayerViewModel player = GetMenuPlayer(sender);
            if (player != null)
            {
                _friendshipViewModel.SendFriendRequest(player);
            }
        }

        private void HandleFriendshipCreated(object sender, int publicTag)
        {
            _viewModel.AddFriend(publicTag);
        }

        private void HandleFriendRequestDeclined(object sender, int publicTag)
        {
            _viewModel.ClearPendingRequest(publicTag);
        }

        private void HandleFriendRemoved(object sender, int publicTag)
        {
            _viewModel.RemoveFriend(publicTag);
        }

        private void HandleFriendRequestReceived(object sender, EventArgs e)
        {
            _viewModel.MarkNotificationsAsUnread();
        }

        private void HandlePlayerProfileClick(object sender, RoutedEventArgs e)
        {
            LobbyPlayerViewModel player = GetMenuPlayer(sender);
            if (player != null)
            {
                PlayerProfile profile = _viewModel.GetPlayerProfile(player);
                GuiPlayerProfile playerProfile = new GuiPlayerProfile(profile);
                playerProfile.Closed += (closedSender, closedArgs) => _viewModel.ApplyProfileChanges(player, profile);
                ShowModal(playerProfile);
            }
        }

        private void HandleRemoveFriendClick(object sender, RoutedEventArgs e)
        {
            _friendToRemove = GetMenuPlayer(sender);
            GuiConfirmDialog confirmDialog = new GuiConfirmDialog(ConfirmDialogKind.RemoveFriend);
            confirmDialog.Closed += HandleRemoveFriendConfirmClosed;
            ShowModal(confirmDialog);
        }

        private void HandleRemoveFriendConfirmClosed(object sender, EventArgs e)
        {
            if ((_friendToRemove != null) && ((GuiConfirmDialog)sender).IsConfirmed)
            {
                _friendshipViewModel.RemoveFriend(_friendToRemove);
            }

            _friendToRemove = null;
        }

        private void HandleSendMessageClick(object sender, RoutedEventArgs e)
        {
            LobbyPlayerViewModel friend = GetMenuPlayer(sender);
            if (friend != null)
            {
                _friendChatViewModel.Open(friend);
            }
        }

        private void HandleMessageMenuOpening(object sender, ContextMenuEventArgs e)
        {
            PlayerMessage message = ((FrameworkElement)sender).DataContext as PlayerMessage;
            e.Handled = !_messageReportCaller.CanReport(message) ? true : false;
        }

        private void HandleReportMessageClick(object sender, RoutedEventArgs e)
        {
            _messageToReport = ((FrameworkElement)sender).DataContext as PlayerMessage;
            GuiConfirmDialog confirmDialog = new GuiConfirmDialog(ConfirmDialogKind.ReportMessage);
            confirmDialog.Closed += HandleReportMessageConfirmClosed;
            ShowModal(confirmDialog);
        }

        private void HandleReportMessageConfirmClosed(object sender, EventArgs e)
        {
            if ((_messageToReport != null) && ((GuiConfirmDialog)sender).IsConfirmed)
            {
                _messageReportCaller.ReportMessage(_messageToReport);
            }

            _messageToReport = null;
        }

        private void HandleNotificationsClick(object sender, RoutedEventArgs e)
        {
            _viewModel.MarkNotificationsAsRead();
            GuiNotifications notifications = new GuiNotifications(_friendshipConnection);
            ShowModal(notifications);
        }

        private void HandleSettingsClick(object sender, RoutedEventArgs e)
        {
            GuiProfilePanel profilePanel = new GuiProfilePanel(_ownProfile);
            ShowModal(profilePanel);
        }

        private void HandleMyProfileClick(object sender, RoutedEventArgs e)
        {
            ShowOwnProfile();
        }

        private void HandleProfileClick(object sender, RoutedEventArgs e)
        {
            ShowOwnProfile();
        }

        private void HandleRankingsClick(object sender, RoutedEventArgs e)
        {
            GuiRankings rankings = new GuiRankings();
            ShowModal(rankings);
        }

        private void HandleHowToPlayClick(object sender, RoutedEventArgs e)
        {
            GuiHouseRules houseRules = new GuiHouseRules();
            ShowModal(houseRules);
        }

        private void HandleScreenClosed(object sender, EventArgs e)
        {
            _viewModel.StopCountdown();
            _viewModel.StopPresence();
            _viewModel.StopChat();
            _challengeViewModel.Stop();
            _friendshipViewModel.Stop();
            _playerModerationViewModel.Stop();
            _playerModerationViewModel.SanctionReceived -= HandleSanctionReceived;
            _playerModerationViewModel.AccountBanned -= HandleAccountBanned;
            _friendshipViewModel.FriendshipCreated -= HandleFriendshipCreated;
            _friendshipViewModel.FriendRequestDeclined -= HandleFriendRequestDeclined;
            _friendshipViewModel.FriendRemoved -= HandleFriendRemoved;
            _friendshipViewModel.FriendRequestReceived -= HandleFriendRequestReceived;
            _friendChatViewModel.OpenConversationChanged -= HandleOpenConversationChanged;
            _friendshipViewModel.SessionExpired -= HandleSessionExpired;
            _challengeViewModel.RoundStarted -= HandleRoundStarted;
            _challengeViewModel.SessionExpired -= HandleSessionExpired;
            _viewModel.PresenceUnavailable -= HandlePresenceUnavailable;
            _viewModel.ChatEntries.CollectionChanged -= HandleChatEntriesChanged;
            Loaded -= HandleScreenLoaded;
            Closed -= HandleScreenClosed;
        }

        private void ShowOwnProfile()
        {
            GuiPlayerProfile playerProfile = new GuiPlayerProfile(_ownProfile);
            playerProfile.Closed += HandleOwnProfileClosed;
            ShowModal(playerProfile);
        }

        private void HandleOwnProfileClosed(object sender, EventArgs e)
        {
            _ownProfileViewModel.RefreshProfile();
        }

        private void HandleOpenConversationChanged(object sender, EventArgs e)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(ScrollFriendMessagesToEnd));
        }

        private void ScrollFriendMessagesToEnd()
        {
            OverlayInsetCommon.ScrollToEnd(lstFriendMessages);
        }

        private void ScrollToLatestEntry()
        {
            if (_viewModel.ChatEntries.Count > 0)
            {
                OverlayInsetCommon.ScrollToEnd(lstMessages);
            }
        }

        private static LobbyPlayerViewModel GetMenuPlayer(object sender)
        {
            return ((FrameworkElement)sender).DataContext as LobbyPlayerViewModel;
        }
    }
}
