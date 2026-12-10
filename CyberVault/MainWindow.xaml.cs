using System.Windows;
using CyberVault.Views;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Threading;
using CyberVault.Views;

namespace CyberVault
{
    public partial class MainWindow : Window
    {
        private const string MasterPassword = "120119";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Unlock_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (MasterPasswordBox.Password != MasterPassword)
            {
                StatusText.Text =
                    "ACCESS DENIED";

                StatusText.Foreground =
                    Brushes.Red;

                return;
            }

            StatusText.Foreground =
                Brushes.Lime;

            StatusText.Text =
                "AUTHENTICATING USER";

            UnlockProgress.Value = 0;

            DispatcherTimer timer = new();

            timer.Interval =
                TimeSpan.FromMilliseconds(30);

            timer.Tick += (s, args) =>
            {
                UnlockProgress.Value += 1;

                if (UnlockProgress.Value > 30)
                {
                    StatusText.Text =
                        "VERIFYING ACCESS TOKEN";
                }

                if (UnlockProgress.Value > 65)
                {
                    StatusText.Text =
                        "DECRYPTING VAULT";
                }

                if (UnlockProgress.Value >= 100)
                {
                    timer.Stop();

                    VaultWindow vault =
                        new VaultWindow();

                    vault.Show();

                    Close();
                }
            };

            timer.Start();
        }
    }
}