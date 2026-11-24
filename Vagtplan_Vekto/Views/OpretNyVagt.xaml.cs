using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for OpretNyVagt.xaml
    /// </summary>
    public partial class OpretNyVagt : Window
    {
        public OpretNyVagt(CreateShiftViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

    }
}
