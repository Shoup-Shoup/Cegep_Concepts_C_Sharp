using System.Configuration;
using System.Data;
using System.Windows;
using ProjetSimulation_Physique.Classes;

namespace ProjetSimulation_Physique
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static List<Particule> Particules = new();
        private static readonly Particule proton = new() { Nom = "Proton", Charge = 1.602E-19, Masse = 1.6726E-27, VitesseDepart = 1.0E5 };
        private static readonly Particule electron = new() { Nom = "Électron", Charge = -1.602E-19, Masse = 9.109E-31, VitesseDepart = 1.0E5 };
        
        
        public static SpectrometreMasse Spectro1 = new() { OrientationChampMagnetique = "Entrant", ChampMagnetique = 0.5 };

        protected override void OnStartup(StartupEventArgs e)
        {
            ChargerDonnees();
        }

        private void ChargerDonnees()
        {
            ChargerParticules();
        }

        private void ChargerParticules()
        {


            Particules.AddRange(proton, electron);
        }
    }
}
