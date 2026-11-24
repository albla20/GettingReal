using System.Collections.ObjectModel;
using System.IO;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;

namespace Vagtplan_Vekto.ViewModels;

public sealed class EmployeeListViewModel : ViewModelBase
{
    private readonly User user;
    private readonly EmployeeService employeeService;
    private readonly INavigationService navigationService;
    private readonly IDialogService dialogService;
    private EmployeeListItem? selectedEmployee;

    public EmployeeListViewModel(
        User user,
        EmployeeService employeeService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        this.user = user;
        this.employeeService = employeeService;
        this.navigationService = navigationService;
        this.dialogService = dialogService;

        Employees = new ObservableCollection<EmployeeListItem>();
        BackCommand = new RelayCommand(_ => navigationService.NavigateTo(NavigationDestination.Main, user));
        AddEmployeeCommand = new RelayCommand(_ => navigationService.NavigateTo(NavigationDestination.CreateEmployee, user));
        EditEmployeeCommand = new RelayCommand(_ => navigationService.NavigateTo(NavigationDestination.EditEmployee, user));
        DeleteEmployeeCommand = new RelayCommand(_ => DeleteEmployee(), _ => IsAdmin && SelectedEmployee is not null);
        LoadEmployees();
    }

    public ObservableCollection<EmployeeListItem> Employees { get; }
    public bool IsAdmin => user.IsAdmin();

    public EmployeeListItem? SelectedEmployee
    {
        get => selectedEmployee;
        set
        {
            if (SetProperty(ref selectedEmployee, value))
            {
                DeleteEmployeeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand BackCommand { get; }
    public RelayCommand AddEmployeeCommand { get; }
    public RelayCommand EditEmployeeCommand { get; }
    public RelayCommand DeleteEmployeeCommand { get; }

    private void LoadEmployees()
    {
        Employees.Clear();
        foreach (User employee in employeeService.GetEmployees())
        {
            Employees.Add(new EmployeeListItem(employee));
        }
    }

    private void DeleteEmployee()
    {
        if (SelectedEmployee is null)
        {
            return;
        }

        if (!dialogService.Confirm(
                $"Er du sikker på, at {SelectedEmployee.DisplayNameWithoutInitials} skal fjernes?",
                "Bekræft sletning"))
        {
            return;
        }

        try
        {
            bool deleted = employeeService.TryDeleteEmployee(
                user,
                SelectedEmployee.User.GetInitials(),
                out string errorMessage);

            if (!deleted)
            {
                dialogService.ShowMessage(errorMessage);
                return;
            }

            dialogService.ShowMessage("Medarbejderen er blevet fjernet!");
            SelectedEmployee = null;
            LoadEmployees();
        }
        catch (IOException)
        {
            dialogService.ShowMessage("Kunne ikke gemme ændringen i brugerfilen.");
        }
        catch (UnauthorizedAccessException)
        {
            dialogService.ShowMessage("Ingen adgang til brugerfilen.");
        }
    }
}

public sealed class EmployeeListItem
{
    public EmployeeListItem(User user)
    {
        User = user;
    }

    public User User { get; }
    public string DisplayName => $"{User.GetFirstName()} {User.GetLastName()} ({User.GetInitials()})";
    public string DisplayNameWithoutInitials => $"{User.GetFirstName()} {User.GetLastName()}";
    public string ContactInformation => $"{User.GetEmail()}  ·  {User.GetPhonenumber()}";
}
