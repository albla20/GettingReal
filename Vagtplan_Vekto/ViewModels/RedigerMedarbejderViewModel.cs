using System.Collections.ObjectModel;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class RedigerMedarbejderViewModel : ViewModelBase
{
    private readonly User _user;
    private readonly EmployeeService _employeeService;
    private readonly IUserInteraction _userInteraction;
    private readonly INavigation _navigation;
    private EmployeeListItem? _selectedEmployee;
    private User? _employeeBeingEdited;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _initials = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _hasError;
    private bool _isFormEnabled;

    public ObservableCollection<EmployeeListItem> Employees { get; } = new();

    public EmployeeListItem? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            if (value is null || !SetProperty(ref _selectedEmployee, value))
            {
                return;
            }

            LoadSelectedEmployee(value.User);
        }
    }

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

    public bool IsFormEnabled
    {
        get => _isFormEnabled;
        private set => SetProperty(ref _isFormEnabled, value);
    }

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    public RedigerMedarbejderViewModel(
        User user,
        EmployeeService employeeService,
        IUserInteraction userInteraction,
        INavigation navigation)
    {
        _user = user;
        _employeeService = employeeService;
        _userInteraction = userInteraction;
        _navigation = navigation;

        foreach (User employee in _employeeService.GetEmployees())
        {
            Employees.Add(new EmployeeListItem(employee));
        }

        SaveCommand = new RelayCommand(_ => Save());
        CancelCommand = new RelayCommand(_ => _navigation.ShowEmployees(_user));
    }

    private void LoadSelectedEmployee(User employee)
    {
        _employeeBeingEdited = employee;
        FullName = $"{employee.GetFirstName()} {employee.GetLastName()}";
        Email = employee.GetEmail();
        PhoneNumber = employee.GetPhonenumber().ToString();
        Initials = employee.GetInitials();
        Password = string.Empty;
        ErrorMessage = string.Empty;
        HasError = false;
        IsFormEnabled = true;
    }

    private void Save()
    {
        if (_employeeBeingEdited is null)
        {
            ShowError("Vælg en medarbejder først.");
            return;
        }

        if (!int.TryParse(PhoneNumber, out int phoneNumber))
        {
            ShowError("Telefonnummeret skal kun indeholde tal.");
            return;
        }

        string password = string.IsNullOrWhiteSpace(Password)
            ? _employeeBeingEdited.GetPassword()
            : Password;

        bool updated = _employeeService.TryUpdateEmployee(
            _employeeBeingEdited.GetInitials(),
            FullName,
            Initials,
            password,
            Email,
            phoneNumber,
            out string errorMessage);

        if (!updated)
        {
            ShowError(errorMessage);
            return;
        }

        _userInteraction.ShowMessage("Medarbejder opdateret.");
        _navigation.ShowEmployees(_user);
    }

    private void ShowError(string message)
    {
        ErrorMessage = message;
        HasError = true;
    }
}
