using System.Windows;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.ViewModels;
using Vagtplan_Vekto.Views;

namespace Vagtplan_Vekto;

public partial class OpretNyVagt : Window
{
    public OpretNyVagt(User user)
    {
        InitializeComponent();

        DataContext = new OpretNyVagtViewModel(
            user,
            ((App)System.Windows.Application.Current).ShiftService,
            new UserFileRepository(),
            new WpfEmployeeDialog(),
            new WpfWindowNavigation());
    }
}
