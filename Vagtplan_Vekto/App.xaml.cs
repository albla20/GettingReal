using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using System.Windows;

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        public ShiftService ShiftService { get; }

        public App()
        {
            ShiftService = new ShiftService(
                new ShiftFileRepository());
        }
    }

}
