using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;

namespace Vagtplan_Vekto.ViewModels;

public sealed class ScheduleViewModel : ViewModelBase
{
    private readonly User user;
    private readonly ShiftService shiftService;
    private readonly INavigationService navigationService;
    private readonly IDialogService dialogService;
    private List<Shift> shifts = new();
    private DateTime selectedMonday;
    private Shift? selectedShift;
    private string noteTitle = "Note til vagt";
    private string noteText = string.Empty;
    private string selectedShiftDetails = string.Empty;
    private bool isNoteOverlayOpen;
    private bool isManageOverlayOpen;
    private string errorMessage = string.Empty;

    public ScheduleViewModel(
        User user,
        ShiftService shiftService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        this.user = user;
        this.shiftService = shiftService;
        this.navigationService = navigationService;
        this.dialogService = dialogService;
        selectedMonday = FindMonday(DateTime.Today);

        Days = new ObservableCollection<ScheduleDayViewModel>();
        TeamHours = new ObservableCollection<string>();

        BackCommand = new RelayCommand(_ => navigationService.NavigateTo(NavigationDestination.Main, user));
        CreateShiftCommand = new RelayCommand(
            _ => navigationService.NavigateTo(NavigationDestination.CreateShift, user),
            _ => CanManageShifts);
        PreviousWeekCommand = new RelayCommand(_ => ChangeWeek(-7));
        NextWeekCommand = new RelayCommand(_ => ChangeWeek(7));
        OpenNoteCommand = new RelayCommand(OpenNote);
        SaveNoteCommand = new RelayCommand(_ => SaveNote(), _ => selectedShift is not null);
        CloseNoteCommand = new RelayCommand(_ => IsNoteOverlayOpen = false);
        OpenManageShiftCommand = new RelayCommand(OpenManageShift, _ => CanManageShifts);
        DeleteShiftCommand = new RelayCommand(_ => DeleteShift(), _ => CanManageShifts && selectedShift is not null);
        CloseManageShiftCommand = new RelayCommand(_ => IsManageOverlayOpen = false);

        LoadShifts();
        UpdateSchedule();
    }

    public ObservableCollection<ScheduleDayViewModel> Days { get; }
    public ObservableCollection<string> TeamHours { get; }
    public bool CanManageShifts => user.IsAdmin();
    public string WeekNumber => $"Uge {ISOWeek.GetWeekOfYear(selectedMonday)}";
    public string WeekDates => $"({selectedMonday:dd. MMM} - {selectedMonday.AddDays(6):dd. MMM})";
    public string SundayDateText => selectedMonday.AddDays(6).ToString("dd. MMM", new CultureInfo("da-DK"));

    public string NoteTitle
    {
        get => noteTitle;
        private set => SetProperty(ref noteTitle, value);
    }

    public string NoteText
    {
        get => noteText;
        set => SetProperty(ref noteText, value);
    }

    public string SelectedShiftDetails
    {
        get => selectedShiftDetails;
        private set => SetProperty(ref selectedShiftDetails, value);
    }

    public bool IsNoteOverlayOpen
    {
        get => isNoteOverlayOpen;
        private set => SetProperty(ref isNoteOverlayOpen, value);
    }

    public bool IsManageOverlayOpen
    {
        get => isManageOverlayOpen;
        private set => SetProperty(ref isManageOverlayOpen, value);
    }

    public string ErrorMessage
    {
        get => errorMessage;
        private set => SetProperty(ref errorMessage, value);
    }

    public RelayCommand BackCommand { get; }
    public RelayCommand CreateShiftCommand { get; }
    public RelayCommand PreviousWeekCommand { get; }
    public RelayCommand NextWeekCommand { get; }
    public RelayCommand OpenNoteCommand { get; }
    public RelayCommand SaveNoteCommand { get; }
    public RelayCommand CloseNoteCommand { get; }
    public RelayCommand OpenManageShiftCommand { get; }
    public RelayCommand DeleteShiftCommand { get; }
    public RelayCommand CloseManageShiftCommand { get; }

    private void LoadShifts()
    {
        try
        {
            shifts = shiftService.GetAllShifts().ToList();
            ErrorMessage = string.Empty;
        }
        catch (IOException)
        {
            shifts.Clear();
            ErrorMessage = "Kunne ikke læse vagtdata.";
        }
        catch (UnauthorizedAccessException)
        {
            shifts.Clear();
            ErrorMessage = "Ingen adgang til vagtdata.";
        }
    }

    private void UpdateSchedule()
    {
        Days.Clear();
        for (int dayIndex = 0; dayIndex < 6; dayIndex++)
        {
            DateTime date = selectedMonday.AddDays(dayIndex);
            Days.Add(new ScheduleDayViewModel(
                date.ToString("dddd", new CultureInfo("da-DK")),
                date.ToString("dd. MMM", new CultureInfo("da-DK")),
                shifts.Where(shift => shift.GetDate().Date == date.Date)));
        }

        DateTime sunday = selectedMonday.AddDays(6);
        List<Shift> weekShifts = shifts
            .Where(shift => shift.GetDate().Date >= selectedMonday.Date &&
                            shift.GetDate().Date <= sunday.Date)
            .ToList();

        TeamHours.Clear();
        foreach (var group in weekShifts
                     .Where(shift => !string.IsNullOrWhiteSpace(shift.EmployeeName))
                     .GroupBy(shift => shift.EmployeeName.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            double hours = group.Sum(shift =>
                Math.Max(0, (shift.PlannedEnd - shift.PlannedStart).TotalHours));
            TeamHours.Add(
                $"{group.First().EmployeeName.Trim()}: {hours.ToString("0.0", CultureInfo.InvariantCulture)} t");
        }

        OnPropertyChanged(nameof(WeekNumber));
        OnPropertyChanged(nameof(WeekDates));
        OnPropertyChanged(nameof(SundayDateText));
    }

    private void ChangeWeek(int days)
    {
        selectedMonday = selectedMonday.AddDays(days);
        UpdateSchedule();
    }

    private void OpenNote(object? parameter)
    {
        if (parameter is not Shift shift)
        {
            return;
        }

        selectedShift = shift;
        NoteTitle = $"Note til vagt - {shift.EmployeeName}";
        NoteText = shift.EmployeeNote;
        IsNoteOverlayOpen = true;
        SaveNoteCommand.RaiseCanExecuteChanged();
    }

    private void SaveNote()
    {
        if (selectedShift is null)
        {
            return;
        }

        selectedShift.EmployeeNote = NoteText.Trim();
        try
        {
            shiftService.SaveShifts(shifts);
            IsNoteOverlayOpen = false;
            UpdateSchedule();
        }
        catch (IOException)
        {
            ErrorMessage = "Kunne ikke gemme noten.";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Ingen adgang til vagtdata.";
        }
    }

    private void OpenManageShift(object? parameter)
    {
        if (!CanManageShifts || parameter is not Shift shift)
        {
            return;
        }

        selectedShift = shift;
        SelectedShiftDetails =
            $"Vagt: {shift.EmployeeName}{Environment.NewLine}{shift.GetDate():dd-MM-yyyy} " +
            $"({shift.PlannedStart:hh\\:mm} - {shift.PlannedEnd:hh\\:mm})";
        IsManageOverlayOpen = true;
        DeleteShiftCommand.RaiseCanExecuteChanged();
    }

    private void DeleteShift()
    {
        if (selectedShift is null || !CanManageShifts)
        {
            return;
        }

        try
        {
            shiftService.DeleteShift(selectedShift);
            IsManageOverlayOpen = false;
            LoadShifts();
            UpdateSchedule();
        }
        catch (IOException)
        {
            ErrorMessage = "Kunne ikke slette vagten.";
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = "Ingen adgang til vagtdata.";
        }
    }

    private static DateTime FindMonday(DateTime date)
    {
        int difference = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.Date.AddDays(-difference);
    }
}

public sealed class ScheduleDayViewModel
{
    public ScheduleDayViewModel(string dayName, string dateText, IEnumerable<Shift> shifts)
    {
        DayName = dayName;
        DateText = dateText;
        Shifts = new ObservableCollection<Shift>(shifts);
    }

    public string DayName { get; }
    public string DateText { get; }
    public ObservableCollection<Shift> Shifts { get; }
}
