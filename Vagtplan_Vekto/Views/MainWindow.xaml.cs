using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace VektoWorkshop
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}