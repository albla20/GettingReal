using System.Windows;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.ViewModels;
using Vagtplan_Vekto.Views;

namespace Vagtplan_Vekto.Models.ViewModels;

public partial class VagtListe : Window
{
    public VagtListe(User user)
    {
        InitializeComponent();

        DataContext = new VagtListeViewModel(
            user,
            ((App)System.Windows.Application.Current).ShiftService,
            new WpfWindowNavigation());
    }
}
