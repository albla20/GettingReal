using System.Windows;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.ViewModels;
using Vagtplan_Vekto.Views;

namespace VektoWorkshop;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();

        DataContext = new LoginViewModel(
            new AuthenticationService(new UserFileRepository()),
            new WpfWindowNavigation());
    }
}
