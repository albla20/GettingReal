using System.Collections.ObjectModel;
using System.Windows.Input;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class MedarbejderViewModel : ViewModelBase
{
    private readonly EmployeeService _employeeService;
    private readonly IUserInteraction _dialog;
    private readonly INavigation _navigation;
    private readonly User _user;
    private EmployeeListItem? _selectedEmployee;

    public ObservableCollection<EmployeeListItem> Employees { get; } = new();

    public ICommand DeleteEmployeeCommand { get; }
    public ICommand AddEmployeeCommand { get; }
    public ICommand EditEmployeeCommand { get; }
    public ICommand BackCommand { get; }

    public bool IsAdmin { get; }

    public EmployeeListItem? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            if (_selectedEmployee == value)
            {
                return;
            }

            _selectedEmployee = value;
            OnPropertyChanged();
        }
    }

    public MedarbejderViewModel(
        User user,
        EmployeeService employeeService,
        IUserInteraction dialog,
        INavigation navigation)
    {
        _user = user;
        _employeeService = employeeService;
        _dialog = dialog;
        _navigation = navigation;
        IsAdmin = user.IsAdmin();

        DeleteEmployeeCommand = new RelayCommand(_ => DeleteSelectedEmployee());
        AddEmployeeCommand = new RelayCommand(_ => _navigation.ShowCreateEmployee(_user));
        EditEmployeeCommand = new RelayCommand(_ => _navigation.ShowEditEmployee(_user));
        BackCommand = new RelayCommand(_ => _navigation.ShowMain(_user));

        LoadEmployees();
    }

    public void LoadEmployees()
    {
        Employees.Clear();

        foreach (User employee in _employeeService.GetEmployees())
        {
            Employees.Add(new EmployeeListItem(employee));
        }

        SelectedEmployee = null;
    }

    private void DeleteSelectedEmployee()
    {
        if (!_user.IsAdmin())
        {
            _dialog.ShowMessage("Kun Admin kan fjerne medarbejdere!");
            return;
        }

        User? employee = SelectedEmployee?.User;

        if (employee is null)
        {
            _dialog.ShowMessage("Vælg den medarbejder, der skal fjernes!");
            return;
        }

        string employeeName =
            $"{employee.GetFirstName()} {employee.GetLastName()}";

        if (!_dialog.Confirm(
                $"Er du sikker på, at {employeeName} skal fjernes?",
                "Bekræft sletning"))
        {
            return;
        }

        bool deleted = _employeeService.TryDeleteEmployee(
            _user,
            employee.GetInitials(),
            out string errorMessage);

        if (!deleted)
        {
            _dialog.ShowMessage(errorMessage);
            return;
        }

        _dialog.ShowMessage("Medarbejderen er blevet fjernet!");
        LoadEmployees();
    }
}