using System.Windows;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.ViewModels;
using Vagtplan_Vekto.Views;

namespace Vagtplan_Vekto;

public partial class OpretMedarbejderVindue : Window
{
    public OpretMedarbejderVindue(User user)
    {
        InitializeComponent();

        DataContext = new OpretMedarbejderViewModel(
            user,
            new EmployeeService(new UserFileRepository()),
            new WpfEmployeeDialog(),
            new WpfWindowNavigation());
    }
}
