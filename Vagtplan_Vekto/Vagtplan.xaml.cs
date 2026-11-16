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
        private readonly string _username;
        private readonly string _role;
        public Vagtplan(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;
        }

        private void BtnBackToMain_Click(object sender, RoutedEventArgs e)
        {
            //tilbage til hovedmenuen
            MainWindow main = new MainWindow(_username, _role);
            main.Show();
            this.Close();
        }
    }
}
