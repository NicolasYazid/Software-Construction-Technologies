using System.Windows;

using GinRummy.Client.Models;
using GinRummy.Client.ViewModels;

namespace GinRummy.Client.Views
{
    /// <summary>
    /// Banned account screen (P10). Serves CU-02 EX-05.
    /// </summary>
    public partial class GuiAccountBanned : GuiModalBase
    {
        public GuiAccountBanned(AccountRestriction restriction)
        {
            InitializeComponent();
            DataContext = ((App)Application.Current).CreateAccountBannedViewModel(restriction.ReasonKey, restriction.MessageKey);
        }

        private void HandleLogOutClick(object sender, RoutedEventArgs e)
        {
            // Leaving only closes the screen because a banned account never gets a session to end (CU-02 EX-05).
            Close();
        }

        private void HandleTermsOfServiceClick(object sender, RoutedEventArgs e)
        {
            GuiTermsOfService termsOfService = new GuiTermsOfService();
            ShowModal(termsOfService);
        }
    }
}
