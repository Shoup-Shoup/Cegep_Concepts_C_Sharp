using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ProjetSimulation_Physique.Classes
{
    public class SpectrometreMasse
    {
        private const int MaxPas = 10_000_000;
        public double ChampMagnetique { get; set; }
        public string OrientationChampMagnetique { get; set; }


        public double IncrémentationTemps { get; set; }
        public int NombrePas { get; private set; }
        public double TempsCalcul { get; private set; }

        public Particule Particule { get; set; }

        //Points de la trajectoire simulée : (temps, x, y) à chaque pas de temps
        public List<(double Temps, double X, double Y)> Trajectoire { get; } = new();


        public double CalculerRayonTheoriqueParticule()
        {
            Particule.RayonTheorique = (Particule.Masse * Particule.VitesseDepart) / (Math.Abs(Particule.Charge) * Math.Abs(ChampMagnetique));

            return Particule.RayonTheorique;
        }

        public double CalculerRayonSimule()
        {
            long startTime = Stopwatch.GetTimestamp();

            //Conditions initiales : en (0, 0), vitesse vers +x
            Particule.PositionX = 0;
            Particule.PositionY = 0;
            Particule.VitesseX = Particule.VitesseDepart;
            Particule.VitesseY = 0;
            NombrePas = 0;

            //On garde la trajectoire pour l'export Excel
            Trajectoire.Clear();
            Trajectoire.Add((0, 0, 0));

            double diametre = 0;

            //La somme des Force circulaire = masse * accélération circulaire
            //Les forces circulaire = La force magnétique
            //Force magnétique = q * v * B * sin 90
            //Le champ magnétique est entrant , donc Fm est perpendiculaire a v
            //en fesant de l'algèbre, on peut trouvé que a_c = (q * B)/m
            //ensuite on prend a_c et v_x et v_y pour toruver a_y et a_x
            double a_c = Particule.Charge * ChampMagnetique / Particule.Masse;


            //on veut observer y quand x est revenue a 0 pour obtenir le diametre
            while (NombrePas < MaxPas)
            {
                double xAvant = Particule.PositionX;
                double yAvant = Particule.PositionY;

                // Accélération avec la vitesse actuelle
                double ax = -a_c * Particule.VitesseY;
                double ay = a_c * Particule.VitesseX;

                // Euler : position puis vitesse
                Particule.PositionX += Particule.VitesseX * IncrémentationTemps;
                Particule.PositionY += Particule.VitesseY * IncrémentationTemps;
                Particule.VitesseX += ax * IncrémentationTemps;
                Particule.VitesseY += ay * IncrémentationTemps;
                NombrePas++;
                Trajectoire.Add((NombrePas * IncrémentationTemps, Particule.PositionX, Particule.PositionY));

                // Retour à la paroi : x passe de positif à <= 0
                if (xAvant > 0 && Particule.PositionX <= 0)
                {
                    // Interpolation pour trouver y quand x = 0
                    double fraction = xAvant / (xAvant - Particule.PositionX);
                    diametre = Math.Abs(yAvant + fraction * (Particule.PositionY - yAvant));
                    break;
                }


            }

            // r = d / 2
            Particule.RayonSimule = diametre / 2;
            TempsCalcul = Stopwatch.GetElapsedTime(startTime).TotalMilliseconds;
            return Particule.RayonSimule;
        }

        //Position théorique au temps t : cercle de rayon r parcouru à la vitesse angulaire w = |q|B/m
        public (double X, double Y) CalculerPositionTheorique(double temps)
        {
            double r = Particule.Masse * Particule.VitesseDepart / (Math.Abs(Particule.Charge) * Math.Abs(ChampMagnetique));
            double w = Math.Abs(Particule.Charge) * Math.Abs(ChampMagnetique) / Particule.Masse;
            int sens = Math.Sign(Particule.Charge * ChampMagnetique); //+1 : tourne vers +y, -1 : vers -y

            return (r * Math.Sin(w * temps), sens * r * (1 - Math.Cos(w * temps)));
        }




    }
}