using System.Collections.ObjectModel;
using System.Linq;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class VagtListeViewModel : ViewModelBase
{
    private readonly User _user;
    private readonly INavigation _navigation;

    public ObservableCollection<ShiftListItem> Shifts { get; } = new();

    public RelayCommand BackCommand { get; }

    public VagtListeViewModel(
        User user,
        ShiftService shiftService,
        INavigation navigation)
    {
        _user = user;
        _navigation = navigation;

        foreach (Shift shift in shiftService.GetAllShifts()
                     .OrderBy(shift => shift.GetDate())
                     .ThenBy(shift => shift.PlannedStart))
        {
            Shifts.Add(new ShiftListItem(shift));
        }

        BackCommand = new RelayCommand(_ => _navigation.ShowMain(_user));
    }
}
