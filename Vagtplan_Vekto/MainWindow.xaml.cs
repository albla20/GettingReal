using System.Windows;
using Vagtplan_Vekto;

namespace VektoWorkshop
{
    public partial class MainWindow : Window
    {
        private readonly string _username;
        private readonly string _role;
        public MainWindow(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;

            WelcomeTextBlock.Text =$"Velkommen, {username}!";

            bool isAdmin = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
            EmployeesButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
            this.Close();
        }

        private void VagtplanButton_Click(object sender, RoutedEventArgs e)
        {
            // Åbner Vagtplan-vinduet og lukker MainWindow
            Vagtplan vagtplanWindow = new Vagtplan(_username, _role);
            Application.Current.MainWindow = vagtplanWindow;
            vagtplanWindow.Show();
            this.Close();
        }
        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.Equals(_role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Kun admin har adgang til medarbejdere.");
                return;
            }

            MedarbejderVindue window = new MedarbejderVindue(_username, _role);
            Application.Current.MainWindow = window;
            window.Show();
            Close();
        }
    }
}