using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace Vagtplan_Vekto
{
    public partial class RedigerMedarbejderVindue : Window
    {
        public RedigerMedarbejderVindue(EditEmployeeViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}