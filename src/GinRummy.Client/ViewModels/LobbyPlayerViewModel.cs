using GinRummy.Client.Mvvm;

namespace GinRummy.Client.ViewModels
{
    // It notifies the changes of its relation because the shared context menu does not rebuild itself when it opens again on the same row.
    public sealed class LobbyPlayerViewModel : ViewModelBase
    {
        private string _username;
        private bool _isFriend;
        private bool _hasPendingRequest;
        private bool _hasUnreadMessage;

        // The tag identifies a player with an account and the guest session identifies a guest, so a change of presence
        // finds its row even when two players share a name.
        public int? PublicTag { get; set; }
        public int? GuestSessionId { get; set; }
        public string RankName { get; set; }
        public int Score { get; set; }
        public bool IsGuest { get; set; }

        // A player can change its name while it is listed, so the name notifies its changes too.
        public string Username
        {
            get { return _username; }
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        public bool IsFriend
        {
            get { return _isFriend; }
            set
            {
                _isFriend = value;
                OnPropertyChanged();
            }
        }

        public bool HasPendingRequest
        {
            get { return _hasPendingRequest; }
            set
            {
                _hasPendingRequest = value;
                OnPropertyChanged();
            }
        }

        public bool HasUnreadMessage
        {
            get { return _hasUnreadMessage; }
            set
            {
                _hasUnreadMessage = value;
                OnPropertyChanged();
            }
        }
    }
}
