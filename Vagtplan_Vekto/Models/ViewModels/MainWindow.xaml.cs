using System.Windows;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto;
using Vagtplan_Vekto.Models.ViewModels;

namespace VektoWorkshop
{
    public partial class MainWindow : Window
    {
        private readonly User _user;

        public MainWindow(User user)
        {
            InitializeComponent();
            _user = user;

            WelcomeTextBlock.Text = $"Velkommen, {user.GetInitials()}!";
            EmployeesButton.Visibility = user.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs  e)
        {
            LoginWindow loginWindow = new LoginWindow();
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
            this.Close();
        }

        private void VagtplanButton_Click(object sender, RoutedEventArgs e)
        {
            // Åbner Vagtplan-vinduet og lukker MainWindow
            Vagtplan vagtplanWindow = new Vagtplan(_user);
            Application.Current.MainWindow = vagtplanWindow;
            vagtplanWindow.Show();
            this.Close();
        }
        private void EmployeesButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!_user.IsAdmin())
            {
                MessageBox.Show("Kun admin har adgang til medarbejdere.");
                return;
            }

            MedarbejderVindue window =
                new MedarbejderVindue(_user);

            Application.Current.MainWindow = window;
            window.Show();
            Close();
        }

        private void ThirdButton_Click(object sender, RoutedEventArgs e)
        {
            VagtListe vagtListeWindow = new VagtListe(_user);

            Application.Current.MainWindow = vagtListeWindow;
            vagtListeWindow.Show();

            this.Close();

        }
    }
}