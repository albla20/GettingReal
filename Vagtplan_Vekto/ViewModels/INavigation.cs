using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public interface INavigation
{
    void ShowLogin();
    void ShowMain(User user);
    void ShowEmployees(User user);
    void ShowCreateEmployee(User user);
    void ShowEditEmployee(User user);
    void ShowShiftList(User user);
    void ShowSchedule(User user);
    void ShowCreateShift(User user);
}
