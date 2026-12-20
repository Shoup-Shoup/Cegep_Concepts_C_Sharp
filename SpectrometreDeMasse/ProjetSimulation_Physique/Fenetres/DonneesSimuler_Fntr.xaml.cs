using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ProjetSimulation_Physique.Classes;

namespace ProjetSimulation_Physique.Fenetres
{
    /// <summary>
    /// Interaction logic for DonneesSimuler_Fntr.xaml
    /// </summary>
    public partial class DonneesSimuler_Fntr : Window
    {
        SpectrometreMasse Spectro = new();
        public DonneesSimuler_Fntr(SpectrometreMasse spectro)
        {
            InitializeComponent();
            Spectro = spectro;
            DataContext = Spectro;

            btn_exporter.Click += Btn_exporter_Click1;
        }

        private void Btn_exporter_Click1(object sender, RoutedEventArgs e)
        {
            try
            {
                string chemin = DataFiles.ExporterFichier(Spectro);
                MessageBox.Show("Les données ont été exportées dans :\n" + chemin);
                this.Close();
            }
            catch (IOException)
            {
                MessageBox.Show("Impossible d'écrire le fichier. Fermez-le dans Excel, puis réessayez.");
            }
        }
        
    }
}

     
