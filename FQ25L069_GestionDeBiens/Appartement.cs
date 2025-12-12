using System.Numerics;

namespace FQ25L069_GestionDeBiens
{
    internal class Appartement : Bien
    {
        public string Adresse { get; set; }
        public int NbreChambre { get; set; }
        public double PrixPetitNettoyage { get; } = 10.25;
        public double PrixGrosNettoyage { get; } = 42.36;

        public override void Decrire()
        {
            base.Decrire();
            Console.WriteLine($"Adresse : {Adresse}");
            Console.WriteLine($"Nombre de chambre : {NbreChambre}");
            Console.WriteLine($"Petit Nettoyage : {PrixPetitNettoyage}");
            Console.WriteLine($"Gros Nettoyage : {PrixGrosNettoyage}");
        }


        public void Nettoyer()
        {
            Console.WriteLine($"L'appartement à l'adresse {Adresse} à été nettoyé");
        }

        public double Retourner(DateTime dateDebut, DateTime dateFin, bool sale = false)
        {
            if (dateFin < dateDebut)
                return 0;            

            double total = CalculerPrix(dateDebut, dateFin);
            Console.WriteLine($"Cout pour les jours de location : {total}");
            double coutNettoyage = (sale ? PrixGrosNettoyage : PrixPetitNettoyage);
            Console.WriteLine($"Cout de nettoyage : {coutNettoyage}");
            
            Nettoyer();
            total += coutNettoyage;
            return Math.Round(total, 2, MidpointRounding.AwayFromZero);
        }


    }
}
