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

namespace Vagtplan_Vekto
{
    /// <summary>
    /// Interaction logic for OpretNyVagt.xaml
    /// </summary>
    public partial class OpretNyVagt : Window
    {
        public OpretNyVagt()
        {
            InitializeComponent();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void BtnBackToVagtplan_Click(object sender, RoutedEventArgs e)
        {
            Vagtplan vagtPlan = new Vagtplan();
            vagtPlan.Show();
            this.Close();
        }

        private void BtnAnnuller_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnGemVagt_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
