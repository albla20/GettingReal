using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Presentation;

public interface INavigationService
{
    void NavigateTo(NavigationDestination destination, User? user = null);
}
