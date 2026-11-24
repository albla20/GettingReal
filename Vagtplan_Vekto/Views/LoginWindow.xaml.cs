using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace VektoWorkshop
{
    public partial class LoginWindow : Window
    {
        public LoginWindow(LoginViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}