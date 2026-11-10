using System.Windows;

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
    }
}