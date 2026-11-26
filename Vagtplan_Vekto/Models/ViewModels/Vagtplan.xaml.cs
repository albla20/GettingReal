using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using VektoWorkshop;

namespace Vagtplan_Vekto
{
    /// Interaction logic for Vagtplan.xaml
    public partial class Vagtplan : Window
    {
        private readonly User _user;
        private readonly ShiftService _shiftService;
        private List<Shift> _shifts = new List<Shift>();
        private DateTime _valgtMandag;
        private Shift? _valgtVagt;

        public Vagtplan(User user)
        {
            InitializeComponent();
            _user = user;
            _shiftService = ((App)System.Windows.Application.Current).ShiftService;

            _valgtMandag = FindMandag(DateTime.Today);

            HentVagter();
            OpdaterVagtplan();

            Medarbjder.Visibility = _user?.IsAdmin() == true ? Visibility.Visible : Visibility.Collapsed;

            this.Loaded += (s, e) =>
            {
                HentVagter();
                OpdaterVagtplan();
            };
        }

        private void HentVagter()
        {
            _shifts = _shiftService.GetAllShifts().ToList();
        }

        private static DateTime FindMandag(DateTime dato)
        {
            int diff = (7 + (dato.DayOfWeek - DayOfWeek.Monday)) % 7;
            return dato.Date.AddDays(-diff);
        }
        private bool CanCurrentUserRelease(Shift shift)
        {
            DateTime shiftStart =
                shift.GetDate().Date.Add(shift.GetPlannedStart());

            return shift.Status == ShiftStatus.Assigned
                && string.Equals(
                    shift.EmployeeName,
                    _user.FullName,
                    StringComparison.OrdinalIgnoreCase)
                && shiftStart > DateTime.Now;
        }
        private bool CanCurrentUserTake(Shift shift)
        {
            DateTime shiftStart = shift.GetDate().Date.Add(shift.GetPlannedStart());
            return shift.Status == ShiftStatus.Available  && shiftStart > DateTime.Now;
        }

        private void OpdaterVagtplan()
        {
            DateTime søndag = _valgtMandag.AddDays(6);
            TxtUgeNummer.Text = $"Uge {ISOWeek.GetWeekOfYear(_valgtMandag)}";
            TxtUgeDatoer.Text = $"({_valgtMandag:dd. MMM} - {søndag:dd. MMM})";

            TextBlock[] datoFelter = { TxtMandagDato, TxtTirsdagDato, TxtOnsdagDato, TxtTorsdagDato, TxtFredagDato, TxtLoerdagDato, TxtSøndagDato };
            ItemsControl[] vagtLister = { MandagListe, TirsdagListe, OnsdagListe, TorsdagListe, FredagListe, LoerdagListe };
            var ugensVagter = _shifts
                .Where(v => v.GetDate().Date >= _valgtMandag &&
                            v.GetDate().Date <= søndag)
                .ToList();

            for (int i = 0; i < 7; i++)
            {
                DateTime dag = _valgtMandag.AddDays(i);
                datoFelter[i].Text = dag.ToString("dd. MMM");
                if (i < vagtLister.Length) vagtLister[i].ItemsSource = ugensVagter.Where(v => v.GetDate().Date == dag).ToList();
            }

            TeamTimerListe.ItemsSource = ugensVagter
                .Where(v => !string.IsNullOrWhiteSpace(v.EmployeeName))
                .GroupBy(v => v.EmployeeName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => $"{g.First().EmployeeName.Trim()}: {g.Sum(v => Math.Max(0, (v.PlannedEnd - v.PlannedStart).TotalHours)).ToString("0.0", CultureInfo.InvariantCulture)} t");
        }

        private void BtnBackToMain_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(_user);
            System.Windows.Application.Current.MainWindow = main;
            main.Show();
            this.Close();
        }

        private void Medarbjder_Click(object sender, RoutedEventArgs e)
        {
            OpretNyVagt nyVagt = new OpretNyVagt(_user);
            System.Windows.Application.Current.MainWindow = nyVagt;
            nyVagt.Show();
            this.Close();
        }

        
        private void BtnNoteIkon_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (sender is not FrameworkElement { DataContext: Shift vagt }) return;

            _valgtVagt = vagt;
            TxtNoteTitel.Text = $"Note til vagt - {vagt.EmployeeName}";
            TxtNoteInput.Text = vagt.EmployeeNote;
            NoteOverlay.Visibility = Visibility.Visible;
        }

        private void BtnGemNote_Click(object sender, RoutedEventArgs e)
        {
            if (_valgtVagt == null) return;

            _valgtVagt.EmployeeNote = TxtNoteInput.Text.Trim();
            _shiftService.SaveShifts(_shifts);
            NoteOverlay.Visibility = Visibility.Collapsed;
            OpdaterVagtplan();
        }

        private void BtnLukNote_Click(object sender, RoutedEventArgs e)
        {
            NoteOverlay.Visibility = Visibility.Collapsed;
        }


        private void Vagtkasse_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: Shift vagt })
            {
                return;
            }

            _valgtVagt = vagt;
            TxtSletVagtInfo.Text =
                $"Vagt: {vagt.DisplayName}\n" +
                $"{vagt.GetDate():dd-MM-yyyy} " +
                $"({vagt.PlannedStart:hh\\:mm} - {vagt.PlannedEnd:hh\\:mm})";

            BtnSletVagt.Visibility = _user.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            BtnAfmeldVagt.Visibility = CanCurrentUserRelease(vagt) ? Visibility.Visible : Visibility.Collapsed;
            BtnTagVagt.Visibility = CanCurrentUserTake(vagt) ? Visibility.Visible : Visibility.Collapsed;
            AdministrerVagtOverlay.Visibility = Visibility.Visible;
        }

        private void BtnSletVagt_Click(object sender, RoutedEventArgs e)
        {
            if (!_user.IsAdmin())
            {
                MessageBox.Show("Kun admin kan slette vagter.");
                return;
            }
            if (_valgtVagt == null) return;

            _shiftService.DeleteShift(_valgtVagt);
            HentVagter();
            AdministrerVagtOverlay.Visibility = Visibility.Collapsed;
            OpdaterVagtplan();
        }
        private void BtnAfmeldVagt_Click(object sender, RoutedEventArgs e)
        {
            if (_valgtVagt == null)
            {
                return;
            }
            try
            {
                _shiftService.ReleaseShift(_valgtVagt, _user, _shifts);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Kunne ikke afmelde vagten", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            HentVagter();
            AdministrerVagtOverlay.Visibility = Visibility.Collapsed;
            OpdaterVagtplan();
        }
        private void BtnTagVagt_Click(object sender, RoutedEventArgs e)
        {
            if (_valgtVagt == null)
            {
                return;
            }
            try
            {
                _shiftService.TakeShift(_valgtVagt, _user, _shifts);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Kunne ikke tage vagten", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            HentVagter();
            AdministrerVagtOverlay.Visibility = Visibility.Collapsed;
            OpdaterVagtplan();
        }

        private void BtnLukAdministrerVagt_Click(object sender, RoutedEventArgs e)
        {
            AdministrerVagtOverlay.Visibility = Visibility.Collapsed;
        }

        private void BtnForrigeUge_Click(object sender, RoutedEventArgs e)
        {
            _valgtMandag = _valgtMandag.AddDays(-7);
            OpdaterVagtplan();
        }

        private void BtnNaesteUge_Click(object sender, RoutedEventArgs e)
        {
            _valgtMandag = _valgtMandag.AddDays(7);
            OpdaterVagtplan();
        }

    }
}
