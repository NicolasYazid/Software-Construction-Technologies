using System;

using GinRummy.Client.Mvvm;

namespace GinRummy.Client.ViewModels
{
    public sealed class PlayerPictureViewModel : ViewModelBase
    {
        private byte[] _picture;

        public PlayerPictureViewModel()
        {
            _picture = Array.Empty<byte>();
        }

        public byte[] Picture
        {
            get { return _picture; }
            set
            {
                _picture = value;
                OnPropertyChanged();
            }
        }
    }
}
