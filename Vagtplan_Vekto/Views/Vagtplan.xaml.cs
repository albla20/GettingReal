using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace Vagtplan_Vekto
{
    public partial class Vagtplan : Window
    {
        public Vagtplan(ScheduleViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
