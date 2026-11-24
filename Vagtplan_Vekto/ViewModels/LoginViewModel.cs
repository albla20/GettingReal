using System.IO;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;

namespace Vagtplan_Vekto.ViewModels;

public sealed class LoginViewModel : ViewModelBase
{
    private readonly AuthenticationService authenticationService;
    private readonly INavigationService navigationService;
    private string initials = string.Empty;
    private string password = string.Empty;
    private string errorMessage = string.Empty;

    public LoginViewModel(
        AuthenticationService authenticationService,
        INavigationService navigationService)
    {
        this.authenticationService = authenticationService;
        this.navigationService = navigationService;
        LoginCommand = new RelayCommand(_ => Login());
    }

    public string Initials
    {
        get => initials;
        set
        {
            if (SetProperty(ref initials, value))
            {
                ErrorMessage = string.Empty;
            }
        }
    }

    public string Password
    {
        get => password;
        set
        {
            if (SetProperty(ref password, value))
            {
                ErrorMessage = string.Empty;
            }
        }
    }

    public string ErrorMessage
    {
        get => errorMessage;
        private set
        {
            if (SetProperty(ref errorMessage, value))
            {
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public RelayCommand LoginCommand { get; }

    private void Login()
    {
        if (string.IsNullOrWhiteSpace(Initials) || string.IsNullOrEmpty(Password))
        {
            ErrorMessage = "Udfyld brugernavn og adgangskode.";
            return;
        }

        try
        {
            User? user = authenticationService.Login(Initials.Trim(), Password);
            if (user is null)
            {
                ErrorMessage = "Forkert indtastet initialer eller adgangskode.";
                Password = string.Empty;
                return;
            }

            navigationService.NavigateTo(NavigationDestination.Main, user);
        }
        catch (IOException)
        {
            ErrorMessage = "Kunne ikke læse brugerfilen.";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Ingen adgang til brugerfilen.";
        }
    }
}
