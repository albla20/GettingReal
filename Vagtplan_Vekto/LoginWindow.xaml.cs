using System;
using System.IO;
using System.Windows;
using Vagtplan_Vekto;
using VektoWorkshop.Services;

namespace VektoWorkshop
{
    public partial class LoginWindow : Window
    {
        private readonly UserFileService userService;

        public LoginWindow()
        {
            InitializeComponent();

            userService = new UserFileService();
        }

        private void LoginButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                ShowError("Udfyld brugernavn og adgangskode.");
                return;
            }

            try
            {
                bool isValid =
                    userService.ValidateLogin(username, password);

                if (isValid)
                {
                    // Login lykkedes - åbn forsiden
                    MainWindow mainWindow =
                        new MainWindow(username);

                    Application.Current.MainWindow = mainWindow;

                    mainWindow.Show();

                    this.Close();
                }
                else
                {
                    ShowError(
                        "Forkert brugernavn eller adgangskode.");

                    PasswordInput.Clear();
                }
            }
            catch (IOException)
            {
                ShowError("Kunne ikke læse brugerfilen.");
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("Ingen adgang til brugerfilen.");
            }
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}