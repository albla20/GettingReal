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
using VektoWorkshop;

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for Vagtplan.xaml
    /// </summary>
    public partial class Vagtplan : Window
    {
        public Vagtplan()
        {
            InitializeComponent();
        }

        private void BtnBackToMain_Click(object sender, RoutedEventArgs e)
        {
            //tilbage til hovedmenuen
            MainWindow main = new MainWindow($"");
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
