using System;
using System.IO;
using System.Windows;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;

namespace VektoWorkshop
{
    public partial class LoginWindow : Window
    {
        private readonly AuthenticationService authenticationService;

        public LoginWindow()
        {
            InitializeComponent();

            authenticationService = new AuthenticationService(new UserFileRepository());
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string initials = InitialsTextBox.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrWhiteSpace(initials) ||
                string.IsNullOrEmpty(password))
            {
                ShowError("Udfyld brugernavn og adgangskode.");
                return;
            }

            try
            {
                User? user = authenticationService.Login(initials, password);

                if (user != null)
                {
                    MainWindow mainWindow =
                        new MainWindow(user);

                    Application.Current.MainWindow = mainWindow;
                    mainWindow.Show();
                    Close();
                }
                else
                {
                    ShowError(
                        "Forkert indtastet initialer eller adgangskode.");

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

        private void InitialsTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}