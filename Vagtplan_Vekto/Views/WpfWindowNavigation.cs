using System.Windows;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Models.ViewModels;
using Vagtplan_Vekto.ViewModels;
using VektoWorkshop;

namespace Vagtplan_Vekto.Views;

public sealed class WpfWindowNavigation : INavigation
{
    public void ShowLogin()
    {
        Show(new LoginWindow());
    }

    public void ShowMain(User user)
    {
        Show(new MainWindow(user));
    }

    public void ShowEmployees(User user)
    {
        Show(new MedarbejderVindue(user));
    }

    public void ShowCreateEmployee(User user)
    {
        Show(new OpretMedarbejderVindue(user));
    }

    public void ShowEditEmployee(User user)
    {
        Show(new RedigerMedarbejderVindue(user));
    }

    public void ShowShiftList(User user)
    {
        Show(new VagtListe(user));
    }

    public void ShowSchedule(User user)
    {
        Show(new Vagtplan(user));
    }

    public void ShowCreateShift(User user)
    {
        Show(new OpretNyVagt(user));
    }

    private static void Show(Window nextWindow)
    {
        Window? currentWindow = System.Windows.Application.Current.MainWindow;

        System.Windows.Application.Current.MainWindow = nextWindow;
        nextWindow.Show();
        currentWindow?.Close();
    }
}
