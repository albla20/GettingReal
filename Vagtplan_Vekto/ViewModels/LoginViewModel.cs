using System.IO;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class LoginViewModel : ViewModelBase
{
    private readonly AuthenticationService _authenticationService;
    private readonly INavigation _navigation;
    private string _initials = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _hasError;

    public string Initials
    {
        get => _initials;
        set => SetProperty(ref _initials, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public bool HasError
    {
        get => _hasError;
        private set => SetProperty(ref _hasError, value);
    }

    public RelayCommand LoginCommand { get; }

    public LoginViewModel(
        AuthenticationService authenticationService,
        INavigation navigation)
    {
        _authenticationService = authenticationService;
        _navigation = navigation;
        LoginCommand = new RelayCommand(_ => Login());
    }

    private void Login()
    {
        string initials = Initials.Trim();

        if (string.IsNullOrWhiteSpace(initials) ||
            string.IsNullOrEmpty(Password))
        {
            ShowError("Udfyld brugernavn og adgangskode.");
            return;
        }

        try
        {
            User? user = _authenticationService.Login(initials, Password);

            if (user is null)
            {
                ShowError("Forkert indtastet initialer eller adgangskode.");
                Password = string.Empty;
                return;
            }

            _navigation.ShowMain(user);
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
        ErrorMessage = message;
        HasError = true;
    }
}
