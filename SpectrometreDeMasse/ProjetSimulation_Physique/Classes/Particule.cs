using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetSimulation_Physique.Classes
{
    public class Particule
    {
        public string Nom { get; set; }
        public double Charge { get; init; }
        public double Masse { get; init; }

        public double VitesseX { get; set; }
        public double VitesseY { get; set; }
        public double VitesseDepart { get; set; }

        public double PositionX { get; set; }
        public double PositionY { get; set; }
        public double RayonTheorique { get; set; }
        public double RayonSimule { get; set; }
        public double PourcentageEcartRayon { get; set; }
       


        public override string ToString()
        {
            return Nom;
        }

        public double CalculerPourcentageEcart()
        {
            return Math.Abs(RayonSimule - RayonTheorique) / RayonTheorique * 100;
        }
    }
}
