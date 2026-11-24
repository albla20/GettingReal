using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;

namespace Vagtplan_Vekto.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly User user;
    private readonly INavigationService navigationService;

    public MainViewModel(User user, INavigationService navigationService)
    {
        this.user = user;
        this.navigationService = navigationService;

        OpenScheduleCommand = new RelayCommand(_ =>
            navigationService.NavigateTo(NavigationDestination.Schedule, user));
        OpenEmployeesCommand = new RelayCommand(
            _ => navigationService.NavigateTo(NavigationDestination.Employees, user),
            _ => IsAdmin);
        LogoutCommand = new RelayCommand(_ =>
            navigationService.NavigateTo(NavigationDestination.Login));
    }

    public string WelcomeMessage => $"Velkommen, {user.GetInitials()}!";
    public bool IsAdmin => user.IsAdmin();

    public RelayCommand OpenScheduleCommand { get; }
    public RelayCommand OpenEmployeesCommand { get; }
    public RelayCommand LogoutCommand { get; }
}
