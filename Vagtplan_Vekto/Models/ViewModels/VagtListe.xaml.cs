
using System.Linq;
using System.Windows;
using Vagtplan_Vekto.Application.Services;
using VektoWorkshop;

namespace Vagtplan_Vekto.Models.ViewModels
{
    public partial class VagtListe : Window
    {

        //opret en variabel
        private readonly ShiftService shiftService;
        private User _user;
        public VagtListe(User user)
        {

            InitializeComponent();

            // bruge servicen til at hente vagterne. (AI)
            _user = user; 
            shiftService = ((App)System.Windows.Application.Current).ShiftService;

            // Hent vagterne og vis dem
            HentVagter();
        }

        private void HentVagter()
        {
            var shifts = shiftService.GetAllShifts() //hent vagterne fra ShiftService(instans readonly)
                .OrderBy(shift => shift.GetDate())
                .ThenBy(shift => shift.PlannedStart)
                .ToList();
            // Sorter først efter dato.
            //Hvis flere vagter er på samme dato, sorter dem efter starttid. (AI)

            ShiftsListBox.ItemsSource = shifts; //Forbind data med UI
        }

       

        private void BtnBackToMain_Click(object sender, RoutedEventArgs e)
        {

            MainWindow main = new MainWindow(_user);
            main.Show();
            Close();
               
        }
    }
}
