using System.Windows;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto
{
    public partial class OpretMedarbejderVindue : Window
    {
        private readonly User _user;
        private readonly EmployeeService _employeeService;

        public OpretMedarbejderVindue(User user)
        {
            InitializeComponent();

            _user = user;
            _employeeService = new EmployeeService(new UserFileRepository());
        }

        private void CreateEmployeeButton_Click(object sender,RoutedEventArgs e)
        {
            if (!int.TryParse(PhoneNumberTextBox.Text, out int phonenumber))
            {
                ShowError("Telefonnummeret skal kun indeholde tal.");
                return;
            }

            bool created = _employeeService.TryCreateEmployee(FullNameTextBox.Text,InitialsTextBox.Text,PasswordInput.Password,EmailTextBox.Text,phonenumber,out string errorMessage);

            if (!created)
            {
                ShowError(errorMessage);
                return;
            }

            MessageBox.Show("Medarbejder oprettet.");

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

        private void InitialsTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void FullNameTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}