using System;
using System.Windows;
using VektoWorkshop;
using VektoWorkshop.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto
{
    public partial class MedarbejderVindue : Window
    {
        private readonly User _user;
        private readonly UserFileService _userService = new UserFileService();

        public MedarbejderVindue(User user)
        {
            InitializeComponent();
            _user = user;

            if (!_user.IsAdmin())
            {
                MessageBox.Show("Kun admin har adgang.");
                MainWindow main = new MainWindow(_user);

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
            MainWindow main = new MainWindow(_user);
            main.Show();
            Close();
        }
    }
}