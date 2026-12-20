using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace ProjetSimulation_Physique.Classes
{
    public static class DataFiles
    {
        //À CHANGER Chemin (Path) où le fichier sera sauvegardé (par défaut : le Bureau)
        public static string Dossier = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        private const string Separateur = ";"; //Excel (français) sépare les colonnes avec le point-virgule

        /// <summary>
        /// Exporte la dernière simulation dans un fichier .csv (ouvrable avec Excel) nommé selon
        /// la particule et le dt. Si le fichier existe déjà, il est remplacé.
        /// Retourne le chemin du fichier.
        /// </summary>
        public static string ExporterFichier(SpectrometreMasse spectro)
        {
            string nomFichier = spectro.Particule.Nom + "_dt_" + spectro.IncrémentationTemps.ToString("G", CultureInfo.InvariantCulture) + ".csv";
            string chemin = Path.Combine(Dossier, nomFichier);

            //Résumé de la simulation, écrit à droite des données
            string[] resume =
            {
                "Particule" + Separateur + spectro.Particule.Nom,
                "dt (s)" + Separateur + Formater(spectro.IncrémentationTemps),
                "Rayon simulé (m)" + Separateur + Formater(spectro.Particule.RayonSimule),
                "Rayon théorique (m)" + Separateur + Formater(spectro.Particule.RayonTheorique),
                "Écart (%)" + Separateur + Formater(spectro.Particule.PourcentageEcartRayon),
                "Nombre de pas" + Separateur + spectro.NombrePas,
                "Temps de calcul (ms)" + Separateur + Formater(spectro.TempsCalcul)
            };

            //UTF8 avec BOM pour que les accents s'affichent bien dans Excel
            using (StreamWriter writer = new StreamWriter(chemin, false, new UTF8Encoding(true)))
            {
                //Entêtes des colonnes
                string entetes = string.Join(Separateur, "Temps", "X Simulé", "Y Simulé", "X Théorique", "Y Théorique");
                writer.WriteLine(entetes + Separateur + Separateur + resume[0]);

                //Une ligne par pas de temps : simulé à côté du théorique
                int nbLignes = Math.Max(spectro.Trajectoire.Count, resume.Length - 1);
                for (int i = 0; i < nbLignes; i++)
                {
                    string ligne;

                    if (i < spectro.Trajectoire.Count)
                    {
                        var point = spectro.Trajectoire[i];
                        var theorique = spectro.CalculerPositionTheorique(point.Temps);

                        ligne = string.Join(Separateur, Formater(point.Temps), Formater(point.X), Formater(point.Y),
                                                        Formater(theorique.X), Formater(theorique.Y));
                    }
                    else
                    {
                        ligne = string.Join(Separateur, "", "", "", "", "");
                    }

                    if (i + 1 < resume.Length)
                        ligne += Separateur + Separateur + resume[i + 1];

                    writer.WriteLine(ligne);
                }
            }

            return chemin;
        }

        //Écrit un nombre avec la culture de l'ordinateur (virgule décimale en français), pour qu'Excel le lise comme un nombre
        private static string Formater(double valeur)
        {
            return valeur.ToString("G10", CultureInfo.CurrentCulture);
        }
    }
}

