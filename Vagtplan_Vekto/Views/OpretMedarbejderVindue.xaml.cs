using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace Vagtplan_Vekto
{
    public partial class OpretMedarbejderVindue : Window
    {
        public OpretMedarbejderVindue(CreateEmployeeViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}