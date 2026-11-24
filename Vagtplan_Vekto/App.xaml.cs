using System.Windows;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;
using Vagtplan_Vekto.Presentation;
using Vagtplan_Vekto.ViewModels;
using VektoWorkshop;

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        public ShiftService ShiftService { get; }
        public AuthenticationService AuthenticationService { get; }
        public EmployeeService EmployeeService { get; }
        public IDialogService DialogService { get; }
        public INavigationService NavigationService { get; }

        public App()
        {
            UserFileRepository userRepository = new UserFileRepository();
            ShiftService = new ShiftService(
                new ShiftFileRepository());
            AuthenticationService = new AuthenticationService(userRepository);
            EmployeeService = new EmployeeService(userRepository);
            DialogService = new WpfDialogService();
            NavigationService = new WpfNavigationService(CreateWindow);
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            NavigationService.NavigateTo(NavigationDestination.Login);
        }

        private Window CreateWindow(NavigationDestination destination, User? user)
        {
            return destination switch
            {
                NavigationDestination.Login => new LoginWindow(
                    new LoginViewModel(AuthenticationService, NavigationService)),
                NavigationDestination.Main => new MainWindow(
                    new MainViewModel(RequireUser(user), NavigationService)),
                NavigationDestination.Schedule => new Vagtplan(
                    new ScheduleViewModel(RequireUser(user), ShiftService, NavigationService, DialogService)),
                NavigationDestination.Employees => new MedarbejderVindue(
                    new EmployeeListViewModel(RequireUser(user), EmployeeService, NavigationService, DialogService)),
                NavigationDestination.CreateEmployee => new OpretMedarbejderVindue(
                    new CreateEmployeeViewModel(RequireUser(user), EmployeeService, NavigationService, DialogService)),
                NavigationDestination.EditEmployee => new RedigerMedarbejderVindue(
                    new EditEmployeeViewModel(RequireUser(user), EmployeeService, NavigationService, DialogService)),
                NavigationDestination.CreateShift => new OpretNyVagt(
                    new CreateShiftViewModel(RequireUser(user), ShiftService, NavigationService, DialogService)),
                _ => throw new ArgumentOutOfRangeException(nameof(destination), destination, "Unknown navigation destination.")
            };
        }

        private static User RequireUser(User? user) =>
            user ?? throw new ArgumentNullException(nameof(user), "This destination requires an authenticated user.");
    }

}
