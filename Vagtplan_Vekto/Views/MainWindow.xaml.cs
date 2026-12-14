using System.Windows;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.ViewModels;
using Vagtplan_Vekto.Views;

namespace VektoWorkshop;

public partial class MainWindow : Window
{
    public MainWindow(User user)
    {
        InitializeComponent();

        DataContext = new MainViewModel(
            user,
            new WpfWindowNavigation(),
            new WpfEmployeeDialog());
    }
}
