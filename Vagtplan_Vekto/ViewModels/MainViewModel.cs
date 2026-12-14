using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly User _user;
    private readonly INavigation _navigation;
    private readonly IUserInteraction _userInteraction;

    public string WelcomeMessage { get; }
    public bool IsAdmin { get; }
    public RelayCommand LogoutCommand { get; }
    public RelayCommand OpenScheduleCommand { get; }
    public RelayCommand OpenEmployeesCommand { get; }
    public RelayCommand OpenShiftListCommand { get; }

    public MainViewModel(
        User user,
        INavigation navigation,
        IUserInteraction userInteraction)
    {
        _user = user;
        _navigation = navigation;
        _userInteraction = userInteraction;

        WelcomeMessage = $"Velkommen, {user.GetInitials()}!";
        IsAdmin = user.IsAdmin();

        LogoutCommand = new RelayCommand(_ => _navigation.ShowLogin());
        OpenScheduleCommand = new RelayCommand(_ => _navigation.ShowSchedule(_user));
        OpenEmployeesCommand = new RelayCommand(_ => OpenEmployees());
        OpenShiftListCommand = new RelayCommand(_ => _navigation.ShowShiftList(_user));
    }

    private void OpenEmployees()
    {
        if (!IsAdmin)
        {
            _userInteraction.ShowMessage("Kun admin har adgang til medarbejdere.");
            return;
        }

        _navigation.ShowEmployees(_user);
    }
}