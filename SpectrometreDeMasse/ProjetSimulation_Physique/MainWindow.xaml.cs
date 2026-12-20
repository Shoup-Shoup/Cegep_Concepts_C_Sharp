using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ProjetSimulation_Physique.Classes;
using ProjetSimulation_Physique.Fenetres;

namespace ProjetSimulation_Physique
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Particule> Particules { get; } = new ObservableCollection<Particule>();
        private Particule? ParticuleSelectionne => cBox_TypeParticule.SelectedItem as Particule;

        private SpectrometreMasse Spectro { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Spectro = App.Spectro1;
            Spectro.Particule = ParticuleSelectionne;

            tBox_IncrementationTemps.Text = null;


            //Ajouter les particules à la list view
            AjouterParticules();
            cBox_TypeParticule.ItemsSource = Particules;

            btn_simuler.Click += Btn_simuler_Click;
        }

        private void Btn_simuler_Click(object sender, RoutedEventArgs e)
        {
            if (ParticuleSelectionne == null)
            {
                MessageBox.Show("Veuillez choisir une particule.");
                return;
            }
            if (!double.TryParse(tBox_IncrementationTemps.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double dt))
            {
                MessageBox.Show("Veuillez choisir une incrémentation de temps");
                return;
            } 
            else
            {
                Spectro.IncrémentationTemps = dt;
                CalculerLesDonnees();

                DonneesSimuler_Fntr donneesSimuler_Fntr = new DonneesSimuler_Fntr(Spectro);
                donneesSimuler_Fntr.ShowDialog();
            }
        }

        private void ChangerParticuleSelectionne(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            stk_Details.IsEnabled = ParticuleSelectionne != null;
        }

        private void AjouterParticules()
        {
            foreach (var clinique in App.Particules)
            {
                Particules.Add(clinique);
            }
        }

        private void CalculerLesDonnees()
        {
            Spectro.Particule = ParticuleSelectionne;
            
            Spectro.CalculerRayonSimule();
            Spectro.CalculerRayonTheoriqueParticule();
            Spectro.Particule.PourcentageEcartRayon = Spectro.Particule.CalculerPourcentageEcart();
        }
    }
}