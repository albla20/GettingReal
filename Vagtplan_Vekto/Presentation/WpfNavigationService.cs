using System.Windows;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Presentation;

public sealed class WpfNavigationService : INavigationService
{
    private readonly Func<NavigationDestination, User?, Window> createWindow;

    public WpfNavigationService(Func<NavigationDestination, User?, Window> createWindow)
    {
        this.createWindow = createWindow;
    }

    public void NavigateTo(NavigationDestination destination, User? user = null)
    {
        Window nextWindow = createWindow(destination, user);
        Window? currentWindow = System.Windows.Application.Current.MainWindow;

        System.Windows.Application.Current.MainWindow = nextWindow;
        nextWindow.Show();
        currentWindow?.Close();
    }
}
