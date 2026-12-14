using System.Windows;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.ViewModels;
using Vagtplan_Vekto.Views;

namespace Vagtplan_Vekto;

public partial class Vagtplan : Window
{
    public Vagtplan(User user)
    {
        InitializeComponent();

        DataContext = new VagtplanViewModel(
            user,
            ((App)System.Windows.Application.Current).ShiftService,
            new WpfEmployeeDialog(),
            new WpfWindowNavigation());
    }
}
