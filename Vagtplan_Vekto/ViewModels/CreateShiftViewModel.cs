using System.IO;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;

namespace Vagtplan_Vekto.ViewModels;

public sealed class CreateShiftViewModel : ViewModelBase
{
    private readonly User user;
    private readonly ShiftService shiftService;
    private readonly INavigationService navigationService;
    private readonly IDialogService dialogService;
    private string employeeName = string.Empty;
    private DateTime? shiftDate = DateTime.Today;
    private string startTime = "08:00";
    private string endTime = "16:00";
    private string note = string.Empty;
    private string errorMessage = string.Empty;
    private bool isSaving;

    public CreateShiftViewModel(
        User user,
        ShiftService shiftService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        this.user = user;
        this.shiftService = shiftService;
        this.navigationService = navigationService;
        this.dialogService = dialogService;
        SaveCommand = new RelayCommand(_ => SaveShift(), _ => !isSaving);
        CancelCommand = new RelayCommand(_ => BackToSchedule());
    }

    public string EmployeeName { get => employeeName; set => SetProperty(ref employeeName, value); }
    public DateTime? ShiftDate { get => shiftDate; set => SetProperty(ref shiftDate, value); }
    public string StartTime { get => startTime; set => SetProperty(ref startTime, value); }
    public string EndTime { get => endTime; set => SetProperty(ref endTime, value); }
    public string Note { get => note; set => SetProperty(ref note, value); }
    public string ErrorMessage { get => errorMessage; private set => SetProperty(ref errorMessage, value); }
    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    private void SaveShift()
    {
        if (ShiftDate is not DateTime date ||
            !TimeSpan.TryParse(StartTime, out TimeSpan start) ||
            !TimeSpan.TryParse(EndTime, out TimeSpan end))
        {
            ErrorMessage = "Tjek at dato samt start- og sluttid (HH:mm) er udfyldt korrekt.";
            return;
        }

        if (end <= start)
        {
            ErrorMessage = "Sluttid skal være efter starttid.";
            return;
        }

        isSaving = true;
        SaveCommand.RaiseCanExecuteChanged();
        try
        {
            string assignedEmployee = string.IsNullOrWhiteSpace(EmployeeName)
                ? "Ikke tildelt"
                : EmployeeName.Trim();
            shiftService.CreateShift(date, start, end, Note.Trim(), assignedEmployee);
            dialogService.ShowMessage("Vagten er oprettet og gemt!");
            BackToSchedule();
        }
        catch (IOException)
        {
            ErrorMessage = "Kunne ikke gemme vagten.";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Ingen adgang til vagtdata.";
        }
        finally
        {
            isSaving = false;
            SaveCommand.RaiseCanExecuteChanged();
        }
    }

    private void BackToSchedule() =>
        navigationService.NavigateTo(NavigationDestination.Schedule, user);
}
