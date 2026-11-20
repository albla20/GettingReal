using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for OpretNyVagt.xaml
    /// </summary>
    public partial class OpretNyVagt : Window
    {
        private User currentUser;
        public OpretNyVagt()
        {
            InitializeComponent();

            // Sætter dags dato som standard i datovælgeren
            DpVagtDato.SelectedDate = DateTime.Today;
        }

        // Gemmer den nye vagt
        private void BtnGemVagt_Click(object sender, RoutedEventArgs e)
        {
            // Validerer at dato, starttid og sluttid er udfyldt korrekt
            if (DpVagtDato.SelectedDate is not DateTime dato ||
                !TimeSpan.TryParse(TxtStartTid.Text, out var start) ||
                !TimeSpan.TryParse(TxtSlutTid.Text, out var slut))
            {
                MessageBox.Show("Tjek at dato samt start- og sluttid (HH:mm) er udfyldt korrekt.");
                return;
            }

            // Opretter selve Shift-objektet ud fra felterne
            var nyVagt = new Shift(dato, start, slut, TxtNote.Text.Trim());

            // TODO: Koble valgt medarbejder på med nyVagt.AssignUser(...)

            // Tilføjer vagten direkte til listen på Shift-klassen
            Shift.AllShifts.Add(nyVagt);

            MessageBox.Show("Vagten er oprettet!");

            // Går tilbage til vagtplanen
            BtnBackToVagtplan_Click(sender, e);
        }

        // Åbner vagtplanen igen og lukker dette vindue
        private void BtnBackToVagtplan_Click(object sender, RoutedEventArgs e)
        {
            new Vagtplan(currentUser).Show();
            Close();
        }
    }
}
