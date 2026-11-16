using System;
using System.Windows;
using VektoWorkshop;
using VektoWorkshop.Services;

namespace Vagtplan_Vekto
{
    public partial class MedarbejderVindue : Window
    {
        private readonly string _loggedInUsername;
        private readonly string _loggedInRole;
        private readonly UserFileService _userService = new UserFileService();

        public MedarbejderVindue(string loggedInUsername, string loggedInRole)
        {
            InitializeComponent();
            _loggedInUsername = loggedInUsername;
            _loggedInRole = loggedInRole;

            if (!string.Equals(_loggedInRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Kun admin har adgang.");
                MainWindow main = new MainWindow(_loggedInUsername, _loggedInRole);
                main.Show();
                Close();
            }
        }

        private void CreateEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            bool created = _userService.TryCreateEmployee(
                FullNameTextBox.Text,
                UsernameTextBox.Text,
                PasswordInput.Password,
                out string errorMessage);

            if (created == true)
            {
                ErrorTextBlock.Visibility = Visibility.Collapsed;
                MessageBox.Show("Medarbejder oprettet.");

                FullNameTextBox.Clear();
                UsernameTextBox.Clear();
                PasswordInput.Clear();
            }
            else
            {
                ErrorTextBlock.Text = errorMessage;
                ErrorTextBlock.Visibility = Visibility.Visible;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(_loggedInUsername, _loggedInRole);
            main.Show();
            Close();
        }
    }
}