using System.Windows;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.ViewModels;
using Vagtplan_Vekto.Views;

namespace Vagtplan_Vekto;

public partial class MedarbejderVindue : Window
{
    public MedarbejderVindue(User user)
    {
        InitializeComponent();

        DataContext = new MedarbejderViewModel(
            user,
            new EmployeeService(new UserFileRepository()),
            new WpfEmployeeDialog(),
            new WpfWindowNavigation());
    }
}
