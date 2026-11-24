using System.Collections.ObjectModel;
using System.IO;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;

namespace Vagtplan_Vekto.ViewModels;

public sealed class EditEmployeeViewModel : ViewModelBase
{
    private readonly User user;
    private readonly EmployeeService employeeService;
    private readonly INavigationService navigationService;
    private readonly IDialogService dialogService;
    private EmployeeListItem? selectedEmployee;
    private string fullName = string.Empty;
    private string email = string.Empty;
    private string phoneNumber = string.Empty;
    private string initials = string.Empty;
    private string password = string.Empty;
    private string errorMessage = string.Empty;

    public EditEmployeeViewModel(
        User user,
        EmployeeService employeeService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        this.user = user;
        this.employeeService = employeeService;
        this.navigationService = navigationService;
        this.dialogService = dialogService;

        Employees = new ObservableCollection<EmployeeListItem>(
            employeeService.GetEmployees().Select(employee => new EmployeeListItem(employee)));
        SaveCommand = new RelayCommand(_ => SaveEmployee(), _ => SelectedEmployee is not null);
        CancelCommand = new RelayCommand(_ => BackToEmployees());
    }

    public ObservableCollection<EmployeeListItem> Employees { get; }
    public bool IsFormEnabled => SelectedEmployee is not null;
    public string FullName { get => fullName; set => SetProperty(ref fullName, value); }
    public string Email { get => email; set => SetProperty(ref email, value); }
    public string PhoneNumber { get => phoneNumber; set => SetProperty(ref phoneNumber, value); }
    public string Initials { get => initials; set => SetProperty(ref initials, value); }
    public string Password { get => password; set => SetProperty(ref password, value); }
    public string ErrorMessage { get => errorMessage; private set => SetProperty(ref errorMessage, value); }

    public EmployeeListItem? SelectedEmployee
    {
        get => selectedEmployee;
        set
        {
            if (!SetProperty(ref selectedEmployee, value))
            {
                return;
            }

            if (value is not null)
            {
                FullName = $"{value.User.GetFirstName()} {value.User.GetLastName()}";
                Email = value.User.GetEmail();
                PhoneNumber = value.User.GetPhonenumber().ToString();
                Initials = value.User.GetInitials();
                Password = string.Empty;
            }

            ErrorMessage = string.Empty;
            OnPropertyChanged(nameof(IsFormEnabled));
            SaveCommand.RaiseCanExecuteChanged();
        }
    }

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    private void SaveEmployee()
    {
        if (SelectedEmployee is null)
        {
            return;
        }

        if (!int.TryParse(PhoneNumber, out int phone))
        {
            ErrorMessage = "Telefonnummeret skal kun indeholde tal.";
            return;
        }

        string updatedPassword = string.IsNullOrWhiteSpace(Password)
            ? SelectedEmployee.User.GetPassword()
            : Password;

        try
        {
            bool updated = employeeService.TryUpdateEmployee(
                SelectedEmployee.User.GetInitials(),
                FullName,
                Initials,
                updatedPassword,
                Email,
                phone,
                out string error);

            if (!updated)
            {
                ErrorMessage = error;
                return;
            }

            dialogService.ShowMessage("Medarbejder opdateret.");
            BackToEmployees();
        }
        catch (IOException)
        {
            ErrorMessage = "Kunne ikke gemme medarbejderen i brugerfilen.";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Ingen adgang til brugerfilen.";
        }
    }

    private void BackToEmployees() =>
        navigationService.NavigateTo(NavigationDestination.Employees, user);
}
