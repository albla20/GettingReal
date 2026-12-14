using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class ShiftListItem
{
    private readonly Shift _shift;

    public string EmployeeName => _shift.EmployeeName;
    public DateTime Date => _shift.GetDate();
    public string EmployeeNote => _shift.EmployeeNote;
    public TimeSpan PlannedStart => _shift.PlannedStart;
    public TimeSpan PlannedEnd => _shift.PlannedEnd;

    public ShiftListItem(Shift shift)
    {
        _shift = shift;
    }
}
