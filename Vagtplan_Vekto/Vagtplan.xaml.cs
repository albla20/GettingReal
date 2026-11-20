using System;
using System.Windows;
using VektoWorkshop;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for Vagtplan.xaml
    /// </summary>
    public partial class Vagtplan : Window
    {
        private readonly User _user;

        public Vagtplan(User user)
        {
            InitializeComponent();
            _user = user;
        }


        private void BtnBackToMain_Click(object sender, RoutedEventArgs e)
        {
            //tilbage til hovedmenuen
            MainWindow main = new MainWindow(_user);
            main.Show();
            this.Close();
        }

        private void Medarbjder_Click(object sender, RoutedEventArgs e)
        {
            //Over til opret vagt vinduet
            OpretNyVagt nyVagt = new OpretNyVagt();
            nyVagt.Show();
            this.Close();

        }
    }
}
