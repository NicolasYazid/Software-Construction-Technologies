using System;
using System.Collections.Specialized;
using System.Windows;

using GinRummy.Client.Controls;
using GinRummy.Client.Models;
using GinRummy.Client.ViewModels;

namespace GinRummy.Client.Views
{
    /// <summary>
    /// Lobby of a guest (P16). Serves CU-02 FA-01 and the guest flows of CU-11 FA-02 and CU-17
    /// FA-02: the guest follows the players, searches them by tag, challenges them
    /// (CU-23, CU-24, CU-25), opens their profiles (CU-27) and reads the chats, but can neither
    /// write, have friends nor enter the rankings until it creates an account (CU-01 FA-05).
    /// </summary>
    public partial class GuiGuestLobby : GuiWindowBase
    {
        private readonly LobbyChatViewModel _viewModel;
        private readonly LobbyChallengeViewModel _challengeViewModel;
        private readonly PlayerModerationViewModel _playerModerationViewModel;

        public GuiGuestLobby()
        {
            InitializeComponent();
            _viewModel = ((App)Application.Current).CreateGuestLobbyViewModel();
            _viewModel.PresenceUnavailable += HandlePresenceUnavailable;
            _viewModel.ChatEntries.CollectionChanged += HandleChatEntriesChanged;
            DataContext = _viewModel;
            _challengeViewModel = ((App)Application.Current).CreateLobbyChallengeViewModel();
            _challengeViewModel.RoundStarted += HandleRoundStarted;
            _challengeViewModel.SessionExpired += HandleSessionExpired;
            pnlChallenges.DataContext = _challengeViewModel;
            _playerModerationViewModel = ((App)Application.Current).CreatePlayerModerationViewModel();
            Loaded += HandleScreenLoaded;
            Closed += HandleScreenClosed;
        }

        // The follow-up of the players starts once the window is on screen, because a failure opens the error dialog over it.
        private void HandleScreenLoaded(object sender, RoutedEventArgs e)
        {
            if (_viewModel.ChatEntries.Count > 0)
            {
                OverlayInsetCommon.ScrollToEnd(lstMessages);
            }

            _viewModel.StartPresence();
            _viewModel.StartChat();
            _challengeViewModel.Start();
        }

        private void HandleChatEntriesChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                OverlayInsetCommon.ScrollToEnd(lstMessages);
            }
        }

        private void HandlePresenceUnavailable(object sender, EventArgs e)
        {
            ShowModal(new GuiErrorDialog(ErrorDialogKind.ServiceUnavailable));
        }

        // A context menu lives outside the visual tree of the window, so its item hands the row it was opened on to the challenge.
        private void HandleChallengeClick(object sender, RoutedEventArgs e)
        {
            LobbyPlayerViewModel player = ((FrameworkElement)sender).DataContext as LobbyPlayerViewModel;
            if (player != null)
            {
                _challengeViewModel.Challenge(player);
            }
        }

        private void HandlePlayerProfileClick(object sender, RoutedEventArgs e)
        {
            LobbyPlayerViewModel player = ((FrameworkElement)sender).DataContext as LobbyPlayerViewModel;
            if (player != null)
            {
                ShowModal(new GuiPlayerProfile(_viewModel.GetPlayerProfile(player)));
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
        }

        private void HandleLogInClick(object sender, RoutedEventArgs e)
        {
            ReturnToMenuWith(new GuiLogIn());
        }

        private void HandleCreateAccountClick(object sender, RoutedEventArgs e)
        {
            ReturnToMenuWith(new GuiSignUp(true));
        }

        private void HandleRankingsClick(object sender, RoutedEventArgs e)
        {
            pnlRankingsNotice.Visibility = Visibility.Visible;
        }

        private void HandleDismissRankingsNoticeClick(object sender, RoutedEventArgs e)
        {
            pnlRankingsNotice.Visibility = Visibility.Collapsed;
        }

        private void HandleHowToPlayClick(object sender, RoutedEventArgs e)
        {
            GuiHouseRules houseRules = new GuiHouseRules();
            ShowModal(houseRules);
        }

        // Leaving the lobby ends the presence subscription, so the other players stop seeing the guest.
        private void HandleScreenClosed(object sender, EventArgs e)
        {
            _viewModel.StopCountdown();
            _viewModel.StopPresence();
            _viewModel.StopChat();
            _challengeViewModel.Stop();
            _challengeViewModel.RoundStarted -= HandleRoundStarted;
            _challengeViewModel.SessionExpired -= HandleSessionExpired;
            _viewModel.PresenceUnavailable -= HandlePresenceUnavailable;
            _viewModel.ChatEntries.CollectionChanged -= HandleChatEntriesChanged;
            Loaded -= HandleScreenLoaded;
            Closed -= HandleScreenClosed;
            ((App)Application.Current).ForgetSignedInPlayer();
        }
    }
}
