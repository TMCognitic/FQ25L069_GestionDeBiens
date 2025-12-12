using System.Text;

namespace FQ25L069_GestionDeBiens
{
    internal abstract class Bien
    {
        public string Nom { get; set; }
        public string Description { get; set; }
        public double PrixParJour { get; set; }

        public virtual void Decrire()
        {
            Console.WriteLine($"Type de bien : {GetType().Name}");
            Console.WriteLine($"Nom : {Nom}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Prix par jour : {PrixParJour}");
        }

        public double CalculerPrix(DateTime dateDebut, DateTime dateFin)
        {
            if (dateFin < dateDebut)
            {
                //Lèvera une erreur
                Console.WriteLine("La date de fin ne peut être antérieur à la date de début");
                return 0;
            }

            TimeSpan timeSpan = dateFin - dateDebut;
            int nbrJour = (int)Math.Round(timeSpan.TotalDays, 0, MidpointRounding.AwayFromZero);

            return nbrJour * PrixParJour;
        }
    }
}
