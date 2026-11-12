using System.Windows;
using Vagtplan_Vekto;

namespace VektoWorkshop
{
    public partial class MainWindow : Window
    {
        public MainWindow(string username)
        {
            InitializeComponent();

            WelcomeTextBlock.Text =
                $"Velkommen, {username}!";
        }

        private void LogoutButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();

            Application.Current.MainWindow = loginWindow;

            loginWindow.Show();

            this.Close();
        }

        private void VagtplanButton_Click(object sender, RoutedEventArgs e)
        {
            // Åbner Vagtplan-vinduet og lukker MainWindow
            Vagtplan vagtplanWindow = new Vagtplan();
            Application.Current.MainWindow = vagtplanWindow;
            vagtplanWindow.Show();
            this.Close();
        }
    }
}