using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace Vagtplan_Vekto
{
    public partial class MedarbejderVindue : Window
    {
        public MedarbejderVindue(EmployeeListViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}