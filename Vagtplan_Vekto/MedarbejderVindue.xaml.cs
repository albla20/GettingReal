using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using VektoWorkshop;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto
{
    public partial class MedarbejderVindue : Window
    {
        private readonly User _user;
        private readonly EmployeeService _employeeService;
        private User? _selectedEmployee;

        public MedarbejderVindue(User user)
        {
            InitializeComponent();

            _user = user;
            _employeeService = new EmployeeService(new UserFileRepository());
            DeleteEmployeeBtn.Visibility = _user.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            List<EmployeeListItem> employees = new List<EmployeeListItem>();

            foreach (User employee in _employeeService.GetEmployees())
            {
                employees.Add(new EmployeeListItem(employee));
            }

            EmployeesList.ItemsSource = employees;
            EmployeeComboBox.ItemsSource = employees;
            EmployeeComboBox.SelectedItem = null;
            _selectedEmployee = null;
        }

        private void EmployeeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeeComboBox.SelectedItem is EmployeeListItem employeeItem)
            {
                _selectedEmployee = employeeItem.User;
            }
            else
            {
                _selectedEmployee = null;
            }
        }

        private void AddEmployeeButton_Click(object sender,RoutedEventArgs e)
        {
            OpretMedarbejderVindue window = new OpretMedarbejderVindue(_user);

            window.Show();
            Close();
        }

        private void EditEmployeeButton_Click(object sender,RoutedEventArgs e)
        {
            RedigerMedarbejderVindue window = new RedigerMedarbejderVindue(_user);

            window.Show();
            Close();
        }

        private void DeleteEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_user.IsAdmin())
            {
                MessageBox.Show("Kun Admin kan fjerne medarbejdere!");
                return;
            }

            if (_selectedEmployee == null)
            {
                MessageBox.Show("Vælg den medarbejder, der skal fjernes!");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Er du sikker på, at {_selectedEmployee.GetFirstName()} {_selectedEmployee.GetLastName()} skal fjernes?",
                "Bekræft sletning",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            bool deleted = _employeeService.TryDeleteEmployee(
                _user,
                _selectedEmployee.GetInitials(),
                out string errorMessage);

            if (!deleted) 
            {
                MessageBox.Show(errorMessage);
                return;
            }

            MessageBox.Show("Medarbejderen er blevet fjernet!");
            LoadEmployees();
        }

        private void BackButton_Click(object sender,RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(_user);
            main.Show();
            Close();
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

            public string ContactInformation =>
                $"{User.GetEmail()}  ·  " +
                $"{User.GetPhonenumber()}";
        }
    }
}