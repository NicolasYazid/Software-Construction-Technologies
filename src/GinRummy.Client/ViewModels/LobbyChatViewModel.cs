using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;

using GinRummy.Client.ChatMessageServiceReference;
using GinRummy.Client.LogInServiceReference;
using GinRummy.Client.Models;
using GinRummy.Client.Mvvm;
using GinRummy.Client.PlayerModerationServiceReference;
using GinRummy.Client.PlayerPresenceServiceReference;
using GinRummy.Client.Services;

namespace GinRummy.Client.ViewModels
{
    public class LobbyChatViewModel : ViewModelBase
    {
        private const string PlayerNotFoundNoticeKey = "Error_SocialPlayerNotFound";
        private const string OwnTagNoticeKey = "Search_OwnTagNotice";
        private const string DisallowedCharactersNoticeKey = "Error_ValDisallowedCharacters";
        private const int MaxLobbyMessages = 50;
        private const int OldestMessageIndex = 0;

        private readonly PlayerPresenceMonitor _presenceMonitor;
        private readonly ChatMessageConnection _chatConnection;
        private readonly ProfilePictureCache _pictureCache;
        private readonly LogInOutcome _signedInPlayer;
        private readonly Queue<PlayerModerationEvent> _queuedSanctions;
        private readonly CountdownViewModel _queuedSanctionCountdown;
        private string _messageDraft;
        private bool _isChatBlocked;
        private bool _isChatUnavailable;
        private bool _hasNoFriends;
        private bool _hasUnreadNotifications;
        private string _banReasonKey;
        private string _banMessageKey;
        private bool _hasBanEnd;
        private DateTime _banEndsAt;
        private string _searchText;
        private string _searchNoticeKey;

        public LobbyChatViewModel(
            PlayerPresenceMonitor presenceMonitor,
            ChatMessageConnection chatConnection,
            ProfilePictureCache pictureCache,
            LogInOutcome signedInPlayer)
        {
            _presenceMonitor = presenceMonitor ?? throw new ArgumentNullException(nameof(presenceMonitor));
            _chatConnection = chatConnection ?? throw new ArgumentNullException(nameof(chatConnection));
            _pictureCache = pictureCache ?? throw new ArgumentNullException(nameof(pictureCache));
            _signedInPlayer = signedInPlayer ?? throw new ArgumentNullException(nameof(signedInPlayer));
            _messageDraft = string.Empty;
            ChatEntries = new ObservableCollection<PlayerMessage>();
            FriendChat = new LobbyFriendChatViewModel(_chatConnection, _signedInPlayer);
            FriendChat.UnreadMessagesChanged += HandleUnreadMessagesChanged;
            MatchChat = new MatchChatViewModel(_chatConnection, _signedInPlayer);
            OnlinePlayers = new ObservableCollection<LobbyPlayerViewModel>();
            MatchesInProgress = new ObservableCollection<MatchPair>();
            UnavailablePlayers = new ObservableCollection<LobbyPlayerViewModel>();
            FriendsOnline = new ObservableCollection<LobbyPlayerViewModel>();
            FriendsInMatch = new ObservableCollection<MatchPair>();
            FriendsUnavailable = new ObservableCollection<LobbyPlayerViewModel>();
            _hasNoFriends = HasNoFriendsListed();
            SortPlayersByRank();
            BanCountdown = new CountdownViewModel(TimeSpan.Zero);
            BanCountdown.Finished += HandleBanCountdownFinished;
            _queuedSanctions = new Queue<PlayerModerationEvent>();
            _queuedSanctionCountdown = new CountdownViewModel(TimeSpan.Zero);
            _queuedSanctionCountdown.Finished += HandleQueuedSanctionCountdownFinished;
            SendMessageCommand = new RelayCommand(SendMessage);
        }

        public event EventHandler PresenceUnavailable;

        public ObservableCollection<PlayerMessage> ChatEntries { get; private set; }
        public LobbyFriendChatViewModel FriendChat { get; private set; }
        public MatchChatViewModel MatchChat { get; private set; }
        public CountdownViewModel BanCountdown { get; private set; }
        public ICommand SendMessageCommand { get; private set; }
        public IList<LobbyPlayerViewModel> OnlinePlayers { get; private set; }
        public IList<MatchPair> MatchesInProgress { get; private set; }
        public int PlayersInMatchCount { get; private set; }
        public IList<LobbyPlayerViewModel> UnavailablePlayers { get; private set; }
        public IList<LobbyPlayerViewModel> FriendsOnline { get; private set; }
        public IList<MatchPair> FriendsInMatch { get; private set; }
        public int FriendsInMatchCount { get; private set; }
        public IList<LobbyPlayerViewModel> FriendsUnavailable { get; private set; }

        public string PlayerName
        {
            get { return _signedInPlayer.Username; }
        }

        public string MessageDraft
        {
            get { return _messageDraft; }
            set
            {
                _messageDraft = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public bool IsChatBlocked
        {
            get { return _isChatBlocked; }
            private set
            {
                _isChatBlocked = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanWriteMessage));
            }
        }

        public bool CanWriteMessage
        {
            get { return !_isChatBlocked && !_isChatUnavailable ? true : false; }
        }

        public string BanReasonKey
        {
            get { return _banReasonKey; }
            private set
            {
                _banReasonKey = value;
                OnPropertyChanged();
            }
        }

        public string BanMessageKey
        {
            get { return _banMessageKey; }
            private set
            {
                _banMessageKey = value;
                OnPropertyChanged();
            }
        }

        public bool HasBanEnd
        {
            get { return _hasBanEnd; }
            private set
            {
                _hasBanEnd = value;
                OnPropertyChanged();
            }
        }

        public bool HasNoFriends
        {
            get { return _hasNoFriends; }
            private set
            {
                _hasNoFriends = value;
                OnPropertyChanged();
            }
        }

        public bool HasUnreadNotifications
        {
            get { return _hasUnreadNotifications; }
            private set
            {
                _hasUnreadNotifications = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get { return _searchText; }
            set
            {
                _searchText = value ?? string.Empty;
                OnPropertyChanged();
                FilterPlayersByTag();
            }
        }

        public string SearchNoticeKey
        {
            get { return _searchNoticeKey; }
            private set
            {
                _searchNoticeKey = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSearchNotice));
            }
        }

        public bool HasSearchNotice
        {
            get { return _searchNoticeKey != null ? true : false; }
        }

        public void MarkNotificationsAsUnread()
        {
            HasUnreadNotifications = true;
        }

        public void MarkNotificationsAsRead()
        {
            HasUnreadNotifications = false;
        }

        public void StopCountdown()
        {
            BanCountdown.Stop();
            _queuedSanctionCountdown.Stop();
        }

        public void ApplySanction(PlayerModerationEvent playerModerationEvent)
        {
            if (playerModerationEvent == null)
            {
                throw new ArgumentNullException(nameof(playerModerationEvent));
            }

            bool isQueuedAfterCurrentBlock = _isChatBlocked && (playerModerationEvent.SanctionStartsAt > DateTime.UtcNow) ? true : false;
            if (isQueuedAfterCurrentBlock)
            {
                QueueSanction(playerModerationEvent);
            }
            else
            {
                BanReasonKey = playerModerationEvent.SanctionReasonKey;
                BanMessageKey = playerModerationEvent.SanctionMessageKey;
                BlockChats(playerModerationEvent.SanctionEndsAt, playerModerationEvent.IsFriendChatBlocked);
            }

            HasUnreadNotifications = true;
        }

        public void StartPresence()
        {
            _presenceMonitor.CurrentStatusReported += HandleCurrentStatusReported;
            _presenceMonitor.PlayerPresenceChanged += HandlePlayerPresenceChanged;
            _presenceMonitor.PlayerProfileChanged += HandlePlayerProfileChanged;
            if (!_presenceMonitor.Start(_signedInPlayer.AccessToken))
            {
                PresenceUnavailable?.Invoke(this, EventArgs.Empty);
            }
        }

        public void StopPresence()
        {
            _presenceMonitor.Stop();
            _presenceMonitor.CurrentStatusReported -= HandleCurrentStatusReported;
            _presenceMonitor.PlayerPresenceChanged -= HandlePlayerPresenceChanged;
            _presenceMonitor.PlayerProfileChanged -= HandlePlayerProfileChanged;
        }

        public void StartChat()
        {
            _chatConnection.LobbyChatHistoryReceived += HandleLobbyChatHistoryReceived;
            _chatConnection.ChatMessageReceived += HandleChatMessageReceived;
            _chatConnection.ChatRestricted += HandleChatRestricted;
            if (!_chatConnection.Start(_signedInPlayer.AccessToken))
            {
                _isChatUnavailable = true;
                OnPropertyChanged(nameof(CanWriteMessage));
            }
        }

        public void StopChat()
        {
            _chatConnection.Stop();
            _chatConnection.LobbyChatHistoryReceived -= HandleLobbyChatHistoryReceived;
            _chatConnection.ChatMessageReceived -= HandleChatMessageReceived;
            _chatConnection.ChatRestricted -= HandleChatRestricted;
        }

        public PlayerProfile GetOwnProfile()
        {
            PlayerProfile profile = new PlayerProfile();
            profile.PublicTag = _signedInPlayer.PublicTag;
            profile.SocialLinks = new List<SocialLink>();
            profile.IsOwnProfile = true;

            return profile;
        }

        public PlayerProfile GetPlayerProfile(LobbyPlayerViewModel player)
        {
            PlayerProfile profile = new PlayerProfile();
            profile.Username = player.Username;
            if (player.PublicTag.HasValue)
            {
                profile.PublicTag = player.PublicTag.Value;
            }

            profile.RankName = player.RankName;
            profile.SocialLinks = new List<SocialLink>();
            profile.IsGuest = player.IsGuest;

            return profile;
        }

        public void ApplyProfileChanges(LobbyPlayerViewModel player, PlayerProfile profile)
        {
            if (profile.IsRemoved)
            {
                RemovePlayer(player);
            }
        }

        public void RemoveFriend(int publicTag)
        {
            LobbyPlayerViewModel onlineFriend = FindByPublicTag(FriendsOnline, publicTag);
            LobbyPlayerViewModel unavailableFriend = FindByPublicTag(FriendsUnavailable, publicTag);
            if (onlineFriend != null)
            {
                FriendsOnline.Remove(onlineFriend);
            }

            if (unavailableFriend != null)
            {
                FriendsUnavailable.Remove(unavailableFriend);
            }

            UpdateRelationOfPlayer(publicTag, false);
            FriendChat.CloseConversationWith(publicTag);
            HasNoFriends = HasNoFriendsListed();
        }

        public void AddFriend(int publicTag)
        {
            LobbyPlayerViewModel onlinePlayer = FindByPublicTag(OnlinePlayers, publicTag);
            LobbyPlayerViewModel unavailablePlayer = FindByPublicTag(UnavailablePlayers, publicTag);
            bool isListedAsFriend = (FindByPublicTag(FriendsOnline, publicTag) != null)
                || (FindByPublicTag(FriendsUnavailable, publicTag) != null)
                ? true
                : false;
            if (!isListedAsFriend && (onlinePlayer != null))
            {
                FriendsOnline.Add(CopyAsFriend(onlinePlayer));
            }
            else if (!isListedAsFriend && (unavailablePlayer != null))
            {
                FriendsUnavailable.Add(CopyAsFriend(unavailablePlayer));
            }

            UpdateRelationOfPlayer(publicTag, true);
            HasNoFriends = HasNoFriendsListed();
        }

        public void ClearPendingRequest(int publicTag)
        {
            UpdateRelationOfPlayer(publicTag, false);
        }

        private void SendMessage()
        {
            string content = _messageDraft.Trim();
            if (CanWriteMessage && (content.Length > 0))
            {
                MessageToSend message = new MessageToSend();
                message.Destination = MessageDestination.Lobby;
                message.Content = content;
                _chatConnection.SendMessage(_signedInPlayer.AccessToken, message);
                MessageDraft = string.Empty;
            }
        }

        private void HandleCurrentStatusReported(object sender, PlayerPresenceReport report)
        {
            ReplacePlayers(OnlinePlayers, report.AllOnlinePlayers);
            ReplacePlayers(UnavailablePlayers, report.AllOfflinePlayers);
            ReplacePlayers(FriendsOnline, report.AllOnlineFriends);
            ReplacePlayers(FriendsUnavailable, report.AllOfflineFriends);
            RefreshUnreadMessageMarks();
            HasNoFriends = HasNoFriendsListed();
        }

        private void HandlePlayerPresenceChanged(object sender, PlayerPresence presence)
        {
            RemovePlayerRow(OnlinePlayers, presence.PublicTag, presence.GuestSessionId);
            RemovePlayerRow(UnavailablePlayers, presence.PublicTag, presence.GuestSessionId);
            RemovePlayerRow(FriendsOnline, presence.PublicTag, presence.GuestSessionId);
            RemovePlayerRow(FriendsUnavailable, presence.PublicTag, presence.GuestSessionId);
            if (presence.Status == PresenceStatus.Online)
            {
                AddPlayer(OnlinePlayers, FriendsOnline, presence);
            }
            else if (!presence.IsGuest)
            {
                AddPlayer(UnavailablePlayers, FriendsUnavailable, presence);
            }

            RefreshUnreadMessageMarks();
            HasNoFriends = HasNoFriendsListed();
        }

        // The rows are renamed in place because a new row would lose the marks of its friendship and of its unread messages.
        private void HandlePlayerProfileChanged(object sender, PlayerProfileChange change)
        {
            foreach (LobbyPlayerViewModel player in GetPlayerGroups().SelectMany(players => players))
            {
                if (player.PublicTag == change.PublicTag)
                {
                    player.Username = change.Username;
                }
            }

            _pictureCache.Refresh(change.PublicTag);
        }

        private void HandleChatRestricted(object sender, ChatAccessOutcome access)
        {
            BanReasonKey = access.RestrictionReasonKey;
            BanMessageKey = access.RestrictionMessageKey;
            BlockChats(access.RestrictionEndsAt, access.IsFriendChatBlocked);
        }

        private void BlockChats(DateTime? endsAt, bool isFriendChatBlocked)
        {
            if (isFriendChatBlocked)
            {
                FriendChat.BlockWriting();
            }

            bool isLaterEnd = endsAt.HasValue && (endsAt.Value > _banEndsAt) ? true : false;
            bool extendsTheBlock = !_isChatBlocked || isLaterEnd ? true : false;
            if (extendsTheBlock)
            {
                HasBanEnd = endsAt.HasValue;
                IsChatBlocked = true;
                MatchChat.BlockWriting(BanReasonKey, BanMessageKey, BanCountdown);
                RestartBanCountdown(endsAt);
            }
        }

        private void RestartBanCountdown(DateTime? endsAt)
        {
            if (endsAt.HasValue)
            {
                _banEndsAt = endsAt.Value;
                BanCountdown.Restart(FindTimeLeftUntil(endsAt.Value));
            }
        }

        private void QueueSanction(PlayerModerationEvent playerModerationEvent)
        {
            _queuedSanctions.Enqueue(playerModerationEvent);
            if (playerModerationEvent.SanctionEndsAt > _banEndsAt)
            {
                RestartBanCountdown(playerModerationEvent.SanctionEndsAt);
            }

            if (_queuedSanctions.Count == 1)
            {
                _queuedSanctionCountdown.Restart(FindTimeLeftUntil(playerModerationEvent.SanctionStartsAt));
            }
        }

        private void HandleQueuedSanctionCountdownFinished(object sender, EventArgs e)
        {
            if (_queuedSanctions.Count == 0)
            {
                return;
            }

            PlayerModerationEvent startedSanction = _queuedSanctions.Dequeue();
            BanReasonKey = startedSanction.SanctionReasonKey;
            BanMessageKey = startedSanction.SanctionMessageKey;
            MatchChat.BlockWriting(BanReasonKey, BanMessageKey, BanCountdown);
            if (startedSanction.IsFriendChatBlocked)
            {
                FriendChat.BlockWriting();
            }
            else
            {
                FriendChat.UnblockWriting();
            }

            if (_queuedSanctions.Count > 0)
            {
                _queuedSanctionCountdown.Restart(FindTimeLeftUntil(_queuedSanctions.Peek().SanctionStartsAt));
            }
        }

        private void HandleBanCountdownFinished(object sender, EventArgs e)
        {
            _queuedSanctions.Clear();
            _queuedSanctionCountdown.Stop();
            IsChatBlocked = false;
            HasBanEnd = false;
            MatchChat.UnblockWriting();
            FriendChat.UnblockWriting();
        }

        private static TimeSpan FindTimeLeftUntil(DateTime moment)
        {
            TimeSpan timeLeft = moment - DateTime.UtcNow;

            return (timeLeft > TimeSpan.Zero) ? timeLeft : TimeSpan.Zero;
        }

        private void HandleLobbyChatHistoryReceived(object sender, List<PlayerMessage> messages)
        {
            foreach (PlayerMessage message in messages)
            {
                AddLobbyMessage(message);
            }
        }

        private void HandleChatMessageReceived(object sender, PlayerMessage message)
        {
            switch (message.Destination)
            {
                case MessageDestination.Lobby:
                    AddLobbyMessage(message);
                    break;
                case MessageDestination.Match:
                    MatchChat.ReceiveMessage(message);
                    break;
                case MessageDestination.Friend:
                    FriendChat.ReceiveMessage(message);
                    break;
                default:
                    break;
            }
        }

        private void HandleUnreadMessagesChanged(object sender, EventArgs e)
        {
            RefreshUnreadMessageMarks();
        }

        private void AddLobbyMessage(PlayerMessage message)
        {
            ChatEntries.Add(message);
            while (ChatEntries.Count > MaxLobbyMessages)
            {
                ChatEntries.RemoveAt(OldestMessageIndex);
            }
        }

        private void RefreshUnreadMessageMarks()
        {
            foreach (IList<LobbyPlayerViewModel> players in GetPlayerGroups())
            {
                foreach (LobbyPlayerViewModel player in players)
                {
                    player.HasUnreadMessage = FriendChat.HasUnreadMessages(player.PublicTag);
                }
            }
        }

        private void RemovePlayer(LobbyPlayerViewModel player)
        {
            RemovePlayerRow(OnlinePlayers, player.PublicTag, player.GuestSessionId);
            RemovePlayerRow(UnavailablePlayers, player.PublicTag, player.GuestSessionId);
            RemovePlayerRow(FriendsOnline, player.PublicTag, player.GuestSessionId);
            RemovePlayerRow(FriendsUnavailable, player.PublicTag, player.GuestSessionId);
            HasNoFriends = HasNoFriendsListed();
        }

        private void FilterPlayersByTag()
        {
            string typedTag = _searchText.Trim();
            Predicate<object> tagFilter = null;
            if (typedTag.Length > 0)
            {
                tagFilter = candidate => TagStartsWith((LobbyPlayerViewModel)candidate, typedTag);
            }

            foreach (IList<LobbyPlayerViewModel> players in GetPlayerGroups())
            {
                CollectionViewSource.GetDefaultView(players).Filter = tagFilter;
            }

            string noticeKey = null;
            if (typedTag.Length > 0)
            {
                noticeKey = FindSearchNoticeKey(typedTag);
            }

            SearchNoticeKey = noticeKey;
        }

        private void SortPlayersByRank()
        {
            foreach (IList<LobbyPlayerViewModel> players in GetPlayerGroups())
            {
                ICollectionView playersView = CollectionViewSource.GetDefaultView(players);
                playersView.SortDescriptions.Add(new SortDescription(nameof(LobbyPlayerViewModel.Score), ListSortDirection.Descending));
                playersView.SortDescriptions.Add(new SortDescription(nameof(LobbyPlayerViewModel.Username), ListSortDirection.Ascending));
            }
        }

        private string FindSearchNoticeKey(string typedTag)
        {
            string noticeKey = null;
            if (!typedTag.All(char.IsDigit))
            {
                noticeKey = DisallowedCharactersNoticeKey;
            }
            else if (typedTag == _signedInPlayer.PublicTag.ToString(CultureInfo.InvariantCulture))
            {
                noticeKey = OwnTagNoticeKey;
            }
            else if (!GetPlayerGroups().SelectMany(players => players).Any(player => TagStartsWith(player, typedTag)))
            {
                noticeKey = PlayerNotFoundNoticeKey;
            }

            return noticeKey;
        }

        private IList<IList<LobbyPlayerViewModel>> GetPlayerGroups()
        {
            IList<IList<LobbyPlayerViewModel>> playerGroups = new List<IList<LobbyPlayerViewModel>>
            {
                OnlinePlayers,
                UnavailablePlayers,
                FriendsOnline,
                FriendsUnavailable
            };

            return playerGroups;
        }

        private static bool TagStartsWith(LobbyPlayerViewModel player, string typedTag)
        {
            return player.PublicTag.HasValue
                && player.PublicTag.Value.ToString(CultureInfo.InvariantCulture).StartsWith(typedTag, StringComparison.Ordinal)
                ? true
                : false;
        }

        private bool HasNoFriendsListed()
        {
            bool hasNoFriendsConnected = (FriendsOnline.Count == 0) && (FriendsInMatch.Count == 0) ? true : false;

            return hasNoFriendsConnected && (FriendsUnavailable.Count == 0) ? true : false;
        }

        private static void ReplacePlayers(IList<LobbyPlayerViewModel> players, IList<PlayerPresence> presences)
        {
            players.Clear();
            foreach (PlayerPresence presence in presences)
            {
                players.Add(CreatePlayer(presence));
            }
        }

        private static void AddPlayer(
            IList<LobbyPlayerViewModel> everyone,
            IList<LobbyPlayerViewModel> friends,
            PlayerPresence presence)
        {
            everyone.Add(CreatePlayer(presence));
            if (presence.IsFriend)
            {
                friends.Add(CreatePlayer(presence));
            }
        }

        private static void RemovePlayerRow(IList<LobbyPlayerViewModel> players, int? publicTag, int? guestSessionId)
        {
            LobbyPlayerViewModel player = players.FirstOrDefault(
                candidate => (candidate.PublicTag == publicTag) && (candidate.GuestSessionId == guestSessionId));
            if (player != null)
            {
                players.Remove(player);
            }
        }

        private static LobbyPlayerViewModel CreatePlayer(PlayerPresence presence)
        {
            LobbyPlayerViewModel player = new LobbyPlayerViewModel();
            player.Username = presence.Username;
            player.PublicTag = presence.PublicTag;
            player.GuestSessionId = presence.GuestSessionId;
            player.RankName = presence.RankName;
            player.Score = presence.Score;
            player.IsFriend = presence.IsFriend;
            player.IsGuest = presence.IsGuest;

            return player;
        }

        private void UpdateRelationOfPlayer(int publicTag, bool isFriend)
        {
            List<IList<LobbyPlayerViewModel>> groupsOfEveryone = new List<IList<LobbyPlayerViewModel>>
            {
                OnlinePlayers,
                UnavailablePlayers
            };
            foreach (IList<LobbyPlayerViewModel> players in groupsOfEveryone)
            {
                LobbyPlayerViewModel player = FindByPublicTag(players, publicTag);
                if (player != null)
                {
                    player.IsFriend = isFriend;
                    player.HasPendingRequest = false;
                }
            }
        }

        private static LobbyPlayerViewModel FindByPublicTag(IList<LobbyPlayerViewModel> players, int publicTag)
        {
            LobbyPlayerViewModel foundPlayer = null;
            foreach (LobbyPlayerViewModel candidate in players)
            {
                if (candidate.PublicTag == publicTag)
                {
                    foundPlayer = candidate;
                }
            }

            return foundPlayer;
        }

        private static LobbyPlayerViewModel CopyAsFriend(LobbyPlayerViewModel player)
        {
            LobbyPlayerViewModel friend = new LobbyPlayerViewModel();
            friend.Username = player.Username;
            friend.PublicTag = player.PublicTag;
            friend.GuestSessionId = player.GuestSessionId;
            friend.RankName = player.RankName;
            friend.Score = player.Score;
            friend.IsFriend = true;
            friend.IsGuest = player.IsGuest;

            return friend;
        }
    }
}
