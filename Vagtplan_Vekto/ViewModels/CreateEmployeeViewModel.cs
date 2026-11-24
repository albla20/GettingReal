using System.IO;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;

namespace Vagtplan_Vekto.ViewModels;

public sealed class CreateEmployeeViewModel : ViewModelBase
{
    private readonly User user;
    private readonly EmployeeService employeeService;
    private readonly INavigationService navigationService;
    private readonly IDialogService dialogService;
    private string fullName = string.Empty;
    private string email = string.Empty;
    private string phoneNumber = string.Empty;
    private string initials = string.Empty;
    private string password = string.Empty;
    private string errorMessage = string.Empty;

    public CreateEmployeeViewModel(
        User user,
        EmployeeService employeeService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        this.user = user;
        this.employeeService = employeeService;
        this.navigationService = navigationService;
        this.dialogService = dialogService;
        CreateCommand = new RelayCommand(_ => CreateEmployee());
        CancelCommand = new RelayCommand(_ => BackToEmployees());
    }

    public string FullName { get => fullName; set => SetProperty(ref fullName, value); }
    public string Email { get => email; set => SetProperty(ref email, value); }
    public string PhoneNumber { get => phoneNumber; set => SetProperty(ref phoneNumber, value); }
    public string Initials { get => initials; set => SetProperty(ref initials, value); }
    public string Password { get => password; set => SetProperty(ref password, value); }
    public string ErrorMessage { get => errorMessage; private set => SetProperty(ref errorMessage, value); }

    public RelayCommand CreateCommand { get; }
    public RelayCommand CancelCommand { get; }

    private void CreateEmployee()
    {
        if (!int.TryParse(PhoneNumber, out int phone))
        {
            ErrorMessage = "Telefonnummeret skal kun indeholde tal.";
            return;
        }

        try
        {
            bool created = employeeService.TryCreateEmployee(
                FullName, Initials, Password, Email, phone, out string error);

            if (!created)
            {
                ErrorMessage = error;
                return;
            }

            dialogService.ShowMessage("Medarbejder oprettet.");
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
