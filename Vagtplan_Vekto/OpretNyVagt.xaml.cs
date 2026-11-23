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
        private bool _erGemt = false;

        //modtager brugeren fra Vagtplan
        public OpretNyVagt(User user = null!)
        {
            InitializeComponent();
            currentUser = user;

            DpVagtDato.SelectedDate = DateTime.Today;
        }

        private void BtnGemVagt_Click(object sender, RoutedEventArgs e)
        {
            if (_erGemt) return;

            if (DpVagtDato.SelectedDate is not DateTime dato ||
                !TimeSpan.TryParse(TxtStartTid.Text, out var start) ||
                !TimeSpan.TryParse(TxtSlutTid.Text, out var slut))
            {
                MessageBox.Show("Tjek at dato samt start- og sluttid (HH:mm) er udfyldt korrekt.");
                return;
            }

            _erGemt = true;

            string medarbejderNavn = TxtMedarbejder.Text.Trim();
            if (string.IsNullOrEmpty(medarbejderNavn))
            {
                medarbejderNavn = "Ikke tildelt";
            }

            var nyVagt = new Shift(dato, start, slut, TxtNote.Text.Trim(), medarbejderNavn);

            Shift.AllShifts.Add(nyVagt);
            Shift.GemVagter();

            MessageBox.Show("Vagten er oprettet og gemt!");

            BtnBackToVagtplan_Click(sender, e);
        }

        //sender currentUser med tilbage til Vagtplan
        private void BtnBackToVagtplan_Click(object sender, RoutedEventArgs e)
        {
            Vagtplan vagtplanWindow = new Vagtplan(currentUser);
            System.Windows.Application.Current.MainWindow = vagtplanWindow;
            vagtplanWindow.Show();
            Close();
        }

    }
}
