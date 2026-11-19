using System;
using System.Windows;
using VektoWorkshop;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;

namespace Vagtplan_Vekto
{
    public partial class MedarbejderVindue : Window
    {
        private readonly User _user;
        private readonly EmployeeService _employeeService;

        public MedarbejderVindue(User user)
        {
            InitializeComponent();
            _user = user;
            _employeeService = new EmployeeService(new UserFileRepository());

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
            int.TryParse(PhoneNumberTextBox.Text, out int phonenumber);
            bool created = _employeeService.TryCreateEmployee(
                FullNameTextBox.Text,
                InitialsTextBox.Text,
                PasswordInput.Password,
                EmailTextBox.Text,
                phonenumber,
                out string errorMessage);

            if (created == true)
            {
                ErrorTextBlock.Visibility = Visibility.Collapsed;
                MessageBox.Show("Medarbejder oprettet.");

                FullNameTextBox.Clear();
                InitialsTextBox.Clear();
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