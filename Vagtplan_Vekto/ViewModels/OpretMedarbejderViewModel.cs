using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class OpretMedarbejderViewModel : ViewModelBase
{
    private readonly User _user;
    private readonly EmployeeService _employeeService;
    private readonly IUserInteraction _userInteraction;
    private readonly INavigation _navigation;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _initials = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _hasError;

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        set => SetProperty(ref _phoneNumber, value);
    }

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

    public RelayCommand CreateEmployeeCommand { get; }
    public RelayCommand CancelCommand { get; }

    public OpretMedarbejderViewModel(
        User user,
        EmployeeService employeeService,
        IUserInteraction userInteraction,
        INavigation navigation)
    {
        _user = user;
        _employeeService = employeeService;
        _userInteraction = userInteraction;
        _navigation = navigation;

        CreateEmployeeCommand = new RelayCommand(_ => CreateEmployee());
        CancelCommand = new RelayCommand(_ => _navigation.ShowEmployees(_user));
    }

    private void CreateEmployee()
    {
        if (!int.TryParse(PhoneNumber, out int phoneNumber))
        {
            ShowError("Telefonnummeret skal kun indeholde tal.");
            return;
        }

        bool created = _employeeService.TryCreateEmployee(
            FullName,
            Initials,
            Password,
            Email,
            phoneNumber,
            out string errorMessage);

        if (!created)
        {
            ShowError(errorMessage);
            return;
        }

        _userInteraction.ShowMessage("Medarbejder oprettet.");
        _navigation.ShowEmployees(_user);
    }

    private void ShowError(string message)
    {
        ErrorMessage = message;
        HasError = true;
    }
}
