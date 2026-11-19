using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto
{
    public partial class RedigerMedarbejderVindue : Window
    {
        private readonly User _user;
        private readonly EmployeeService _employeeService;
        private User? _selectedEmployee;

        public RedigerMedarbejderVindue(User user)
        {
            InitializeComponent();

            _user = user;
            _employeeService =
                new EmployeeService(new UserFileRepository());

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            List<EmployeeListItem> employees = new List<EmployeeListItem>();

            foreach (User employee in _employeeService.GetEmployees())
            {
                employees.Add(new EmployeeListItem(employee));
            }
            EmployeeComboBox.ItemsSource = employees;
        }

        private void EmployeeComboBox_SelectionChanged(object sender,SelectionChangedEventArgs e)
        {
            if (EmployeeComboBox.SelectedItem
                is not EmployeeListItem employeeItem)
            {
                return;
            }

            _selectedEmployee = employeeItem.User;

            FullNameTextBox.IsEnabled = true;
            EmailTextBox.IsEnabled = true;
            PhoneNumberTextBox.IsEnabled = true;
            InitialsTextBox.IsEnabled = true;
            PasswordInput.IsEnabled = true;
            SaveButton.IsEnabled = true;

            FullNameTextBox.Text = $"{_selectedEmployee.GetFirstName()} " + $"{_selectedEmployee.GetLastName()}";

            EmailTextBox.Text = _selectedEmployee.GetEmail();

            PhoneNumberTextBox.Text = _selectedEmployee.GetPhonenumber().ToString();

            InitialsTextBox.Text = _selectedEmployee.GetInitials();

            PasswordInput.Clear();
            ErrorTextBlock.Visibility = Visibility.Collapsed;
        }

        private void SaveButton_Click(object sender,RoutedEventArgs e)
        {
            if (_selectedEmployee == null)
            {
                ShowError("Vælg en medarbejder først.");
                return;
            }

            if (!int.TryParse(PhoneNumberTextBox.Text,out int phonenumber))
            {
                ShowError("Telefonnummeret skal kun indeholde tal.");

                return;
            }
            string password =
                string.IsNullOrWhiteSpace(PasswordInput.Password)
                    ? _selectedEmployee.GetPassword()
                    : PasswordInput.Password;

            bool updated =
                _employeeService.TryUpdateEmployee(_selectedEmployee.GetInitials(),FullNameTextBox.Text,InitialsTextBox.Text,password,EmailTextBox.Text,phonenumber,out string errorMessage);

            if (!updated)
            {
                ShowError(errorMessage);
                return;
            }

            MessageBox.Show("Medarbejder opdateret.");

            MedarbejderVindue window = new MedarbejderVindue(_user);

            window.Show();
            Close();
        }

        private void CancelButton_Click(object sender,RoutedEventArgs e)
        {
            MedarbejderVindue window = new MedarbejderVindue(_user);

            window.Show();
            Close();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }

        private sealed class EmployeeListItem
        {
            public EmployeeListItem(User user)
            {
                User = user;
            }

            public User User { get; }

            public string DisplayName =>
                $"{User.GetFirstName()} " +
                $"{User.GetLastName()} " +
                $"({User.GetInitials()})";
        }
    }
}