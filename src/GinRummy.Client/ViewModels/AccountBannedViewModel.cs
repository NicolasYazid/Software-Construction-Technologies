using GinRummy.Client.Mvvm;

namespace GinRummy.Client.ViewModels
{
    public class AccountBannedViewModel : ViewModelBase
    {
        public AccountBannedViewModel(string banReasonKey, string banMessageKey)
        {
            BanReasonKey = banReasonKey;
            BanMessageKey = banMessageKey;
        }

        public string BanReasonKey { get; private set; }
        public string BanMessageKey { get; private set; }
    }
}
