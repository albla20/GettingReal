using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class VagtplanViewModel : ViewModelBase
{
    private readonly User _user;
    private readonly ShiftService _shiftService;
    private readonly IUserInteraction _userInteraction;
    private readonly INavigation _navigation;
    private List<Shift> _shifts = new();
    private DateTime _selectedMonday;
    private Shift? _selectedShift;
    private string _noteTitle = "Note til vagt";
    private string _noteText = string.Empty;
    private string _shiftInfo = string.Empty;
    private bool _isNoteOverlayVisible;
    private bool _isManageOverlayVisible;
    private bool _canDeleteSelectedShift;
    private bool _canReleaseSelectedShift;
    private bool _canTakeSelectedShift;

    public bool IsAdmin => _user.IsAdmin();

    public string WeekNumber =>
        $"Uge {ISOWeek.GetWeekOfYear(_selectedMonday)}";

    public string WeekDateRange =>
        $"({_selectedMonday:dd. MMM} - {_selectedMonday.AddDays(6):dd. MMM})";

    public string MondayDate => _selectedMonday.ToString("dd. MMM");
    public string TuesdayDate => _selectedMonday.AddDays(1).ToString("dd. MMM");
    public string WednesdayDate => _selectedMonday.AddDays(2).ToString("dd. MMM");
    public string ThursdayDate => _selectedMonday.AddDays(3).ToString("dd. MMM");
    public string FridayDate => _selectedMonday.AddDays(4).ToString("dd. MMM");
    public string SaturdayDate => _selectedMonday.AddDays(5).ToString("dd. MMM");
    public string SundayDate => _selectedMonday.AddDays(6).ToString("dd. MMM");

    public ObservableCollection<Shift> MondayShifts { get; } = new();
    public ObservableCollection<Shift> TuesdayShifts { get; } = new();
    public ObservableCollection<Shift> WednesdayShifts { get; } = new();
    public ObservableCollection<Shift> ThursdayShifts { get; } = new();
    public ObservableCollection<Shift> FridayShifts { get; } = new();
    public ObservableCollection<Shift> SaturdayShifts { get; } = new();
    public ObservableCollection<string> TeamHours { get; } = new();

    public string NoteTitle
    {
        get => _noteTitle;
        private set => SetProperty(ref _noteTitle, value);
    }

    public string NoteText
    {
        get => _noteText;
        set => SetProperty(ref _noteText, value);
    }

    public string ShiftInfo
    {
        get => _shiftInfo;
        private set => SetProperty(ref _shiftInfo, value);
    }

    public bool IsNoteOverlayVisible
    {
        get => _isNoteOverlayVisible;
        private set => SetProperty(ref _isNoteOverlayVisible, value);
    }

    public bool IsManageOverlayVisible
    {
        get => _isManageOverlayVisible;
        private set => SetProperty(ref _isManageOverlayVisible, value);
    }

    public bool CanDeleteSelectedShift
    {
        get => _canDeleteSelectedShift;
        private set => SetProperty(ref _canDeleteSelectedShift, value);
    }

    public bool CanReleaseSelectedShift
    {
        get => _canReleaseSelectedShift;
        private set => SetProperty(ref _canReleaseSelectedShift, value);
    }

    public bool CanTakeSelectedShift
    {
        get => _canTakeSelectedShift;
        private set => SetProperty(ref _canTakeSelectedShift, value);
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
    public RelayCommand ReleaseShiftCommand { get; }
    public RelayCommand TakeShiftCommand { get; }
    public RelayCommand CloseManageShiftCommand { get; }

    public VagtplanViewModel(
        User user,
        ShiftService shiftService,
        IUserInteraction userInteraction,
        INavigation navigation)
    {
        _user = user;
        _shiftService = shiftService;
        _userInteraction = userInteraction;
        _navigation = navigation;
        _selectedMonday = FindMonday(DateTime.Today);

        BackCommand = new RelayCommand(_ => _navigation.ShowMain(_user));
        CreateShiftCommand = new RelayCommand(_ => _navigation.ShowCreateShift(_user));
        PreviousWeekCommand = new RelayCommand(_ => ChangeWeek(-7));
        NextWeekCommand = new RelayCommand(_ => ChangeWeek(7));
        OpenNoteCommand = new RelayCommand(OpenNote);
        SaveNoteCommand = new RelayCommand(_ => SaveNote());
        CloseNoteCommand = new RelayCommand(_ => IsNoteOverlayVisible = false);
        OpenManageShiftCommand = new RelayCommand(OpenManageShift);
        DeleteShiftCommand = new RelayCommand(_ => DeleteShift());
        ReleaseShiftCommand = new RelayCommand(_ => ReleaseShift());
        TakeShiftCommand = new RelayCommand(_ => TakeShift());
        CloseManageShiftCommand = new RelayCommand(
            _ => IsManageOverlayVisible = false);

        ReloadShifts();
    }

    private static DateTime FindMonday(DateTime date)
    {
        int difference = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.Date.AddDays(-difference);
    }

    private void ChangeWeek(int days)
    {
        _selectedMonday = _selectedMonday.AddDays(days);
        OnPropertyChanged(nameof(WeekNumber));
        OnPropertyChanged(nameof(WeekDateRange));
        OnPropertyChanged(nameof(MondayDate));
        OnPropertyChanged(nameof(TuesdayDate));
        OnPropertyChanged(nameof(WednesdayDate));
        OnPropertyChanged(nameof(ThursdayDate));
        OnPropertyChanged(nameof(FridayDate));
        OnPropertyChanged(nameof(SaturdayDate));
        OnPropertyChanged(nameof(SundayDate));
        RefreshWeek();
    }

    private void ReloadShifts()
    {
        _shifts = _shiftService.GetAllShifts().ToList();
        RefreshWeek();
    }

    private void RefreshWeek()
    {
        DateTime sunday = _selectedMonday.AddDays(6);
        List<Shift> weekShifts = _shifts
            .Where(shift =>
                shift.GetDate().Date >= _selectedMonday &&
                shift.GetDate().Date <= sunday)
            .ToList();

        FillDay(MondayShifts, weekShifts, _selectedMonday);
        FillDay(TuesdayShifts, weekShifts, _selectedMonday.AddDays(1));
        FillDay(WednesdayShifts, weekShifts, _selectedMonday.AddDays(2));
        FillDay(ThursdayShifts, weekShifts, _selectedMonday.AddDays(3));
        FillDay(FridayShifts, weekShifts, _selectedMonday.AddDays(4));
        FillDay(SaturdayShifts, weekShifts, _selectedMonday.AddDays(5));

        TeamHours.Clear();
        foreach (var group in weekShifts
                     .Where(shift => !string.IsNullOrWhiteSpace(shift.EmployeeName))
                     .GroupBy(
                         shift => shift.EmployeeName.Trim(),
                         StringComparer.OrdinalIgnoreCase))
        {
            double hours = group.Sum(
                shift => Math.Max(
                    0,
                    (shift.PlannedEnd - shift.PlannedStart).TotalHours));

            TeamHours.Add(
                $"{group.First().EmployeeName.Trim()}: " +
                $"{hours.ToString("0.0", CultureInfo.InvariantCulture)} t");
        }
    }

    private static void FillDay(
        ObservableCollection<Shift> destination,
        IEnumerable<Shift> weekShifts,
        DateTime date)
    {
        destination.Clear();

        foreach (Shift shift in weekShifts.Where(
                     shift => shift.GetDate().Date == date))
        {
            destination.Add(shift);
        }
    }

    private void OpenNote(object? parameter)
    {
        if (parameter is not Shift shift)
        {
            return;
        }

        _selectedShift = shift;
        NoteTitle = $"Note til vagt - {shift.EmployeeName}";
        NoteText = shift.EmployeeNote;
        IsNoteOverlayVisible = true;
    }

    private void SaveNote()
    {
        if (_selectedShift is null)
        {
            return;
        }

        _selectedShift.EmployeeNote = NoteText.Trim();
        _shiftService.SaveShifts(_shifts);
        IsNoteOverlayVisible = false;
        ReloadShifts();
    }

    private void OpenManageShift(object? parameter)
    {
        if (parameter is not Shift shift)
        {
            return;
        }

        _selectedShift = shift;
        ShiftInfo =
            $"Vagt: {shift.DisplayName}\n" +
            $"{shift.GetDate():dd-MM-yyyy} " +
            $"({shift.PlannedStart:hh\\:mm} - {shift.PlannedEnd:hh\\:mm})";

        CanDeleteSelectedShift = _user.IsAdmin();
        CanReleaseSelectedShift = CanCurrentUserRelease(shift);
        CanTakeSelectedShift = CanCurrentUserTake(shift);
        IsManageOverlayVisible = true;
    }

    private bool CanCurrentUserRelease(Shift shift)
    {
        DateTime shiftStart =
            shift.GetDate().Date.Add(shift.GetPlannedStart());

        return shift.Status == ShiftStatus.Assigned
            && string.Equals(
                shift.EmployeeName,
                _user.FullName,
                StringComparison.OrdinalIgnoreCase)
            && shiftStart > DateTime.Now;
    }

    private static bool CanCurrentUserTake(Shift shift)
    {
        DateTime shiftStart =
            shift.GetDate().Date.Add(shift.GetPlannedStart());

        return shift.Status == ShiftStatus.Available
            && shiftStart > DateTime.Now;
    }

    private void DeleteShift()
    {
        if (!_user.IsAdmin())
        {
            _userInteraction.ShowMessage("Kun admin kan slette vagter.");
            return;
        }

        if (_selectedShift is null)
        {
            return;
        }

        _shiftService.DeleteShift(_selectedShift);
        IsManageOverlayVisible = false;
        ReloadShifts();
    }

    private void ReleaseShift()
    {
        if (_selectedShift is null)
        {
            return;
        }

        try
        {
            _shiftService.ReleaseShift(_selectedShift, _user, _shifts);
        }
        catch (InvalidOperationException exception)
        {
            _userInteraction.ShowWarning(
                exception.Message,
                "Kunne ikke afmelde vagten");
            return;
        }

        IsManageOverlayVisible = false;
        ReloadShifts();
    }

    private void TakeShift()
    {
        if (_selectedShift is null)
        {
            return;
        }

        try
        {
            _shiftService.TakeShift(_selectedShift, _user, _shifts);
        }
        catch (InvalidOperationException exception)
        {
            _userInteraction.ShowWarning(
                exception.Message,
                "Kunne ikke tage vagten");
            return;
        }

        IsManageOverlayVisible = false;
        ReloadShifts();
    }
}
