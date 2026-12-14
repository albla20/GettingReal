using System.Collections.ObjectModel;
using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class OpretNyVagtViewModel : ViewModelBase
{
    private readonly User _currentUser;
    private readonly ShiftService _shiftService;
    private readonly IUserInteraction _userInteraction;
    private readonly INavigation _navigation;
    private User? _selectedEmployee;
    private DateTime? _shiftDate;
    private string _startTime = "08:00";
    private string _endTime = "16:00";
    private string _note = string.Empty;
    private bool _isSaved;

    public ObservableCollection<User> Employees { get; }

    public User? SelectedEmployee
    {
        get => _selectedEmployee;
        set => SetProperty(ref _selectedEmployee, value);
    }

    public DateTime? ShiftDate
    {
        get => _shiftDate;
        set => SetProperty(ref _shiftDate, value);
    }

    public string StartTime
    {
        get => _startTime;
        set => SetProperty(ref _startTime, value);
    }

    public string EndTime
    {
        get => _endTime;
        set => SetProperty(ref _endTime, value);
    }

    public string Note
    {
        get => _note;
        set => SetProperty(ref _note, value);
    }

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    public OpretNyVagtViewModel(
        User currentUser,
        ShiftService shiftService,
        IUserRepository userRepository,
        IUserInteraction userInteraction,
        INavigation navigation)
    {
        _currentUser = currentUser;
        _shiftService = shiftService;
        _userInteraction = userInteraction;
        _navigation = navigation;

        Employees = new ObservableCollection<User>(userRepository.GetAllUsers());
        SelectedEmployee = Employees.FirstOrDefault(
            user => user.GetInitials() == currentUser.GetInitials());
        ShiftDate = DateTime.Today;

        SaveCommand = new RelayCommand(_ => Save());
        CancelCommand = new RelayCommand(_ => _navigation.ShowSchedule(_currentUser));
    }

    private void Save()
    {
        if (_isSaved)
        {
            return;
        }

        if (ShiftDate is not DateTime date ||
            !TimeSpan.TryParse(StartTime, out TimeSpan start) ||
            !TimeSpan.TryParse(EndTime, out TimeSpan end))
        {
            _userInteraction.ShowMessage(
                "Tjek at dato samt start- og sluttid (HH:mm) er udfyldt korrekt.");
            return;
        }

        _isSaved = true;

        string employeeName = SelectedEmployee?.FullName ?? "Ikke tildelt";

        _shiftService.CreateShift(
            date,
            start,
            end,
            Note.Trim(),
            employeeName);

        _userInteraction.ShowMessage("Vagten er oprettet og gemt!");
        _navigation.ShowSchedule(_currentUser);
    }
}
