using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Infrastructure.Repositories;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for OpretNyVagt.xaml
    /// </summary>
    public partial class OpretNyVagt : Window
    {
        private readonly User currentUser;
        private readonly ShiftService shiftService;
        private readonly UserFileRepository userRepository;
        private bool _erGemt = false;

        public ObservableCollection<User> Medarbejdere { get; set; }
        public User? ValgtMedarbejder { get; set; }

        public OpretNyVagt(User user = null!)
        {
            InitializeComponent();
            currentUser = user;
            shiftService = ((App)System.Windows.Application.Current).ShiftService;
            userRepository = new UserFileRepository();

            Medarbejdere = new ObservableCollection<User>(userRepository.GetAllUsers());
            ValgtMedarbejder = Medarbejdere.FirstOrDefault(u => u.GetInitials() == currentUser?.GetInitials());

            DataContext = this;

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

            string medarbejderNavn = ValgtMedarbejder?.FullName ?? "Ikke tildelt";

            shiftService.CreateShift(
                dato,
                start,
                slut,
                TxtNote.Text.Trim(),
                medarbejderNavn);

            MessageBox.Show("Vagten er oprettet og gemt!");

            BtnBackToVagtplan_Click(sender, e);
        }

        private void BtnBackToVagtplan_Click(object sender, RoutedEventArgs e)
        {
            Vagtplan vagtplanWindow = new Vagtplan(currentUser);
            System.Windows.Application.Current.MainWindow = vagtplanWindow;
            vagtplanWindow.Show();
            Close();
        }

    }
}
