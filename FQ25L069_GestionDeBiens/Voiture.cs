namespace FQ25L069_GestionDeBiens
{
    internal class Voiture : Bien
    {
        public string Plaque { get; }
        public int Km { get; private set; }
        public double PrixKm { get; } = .4209;

        public Voiture(string plaque, int kmDepart)
        {
            Plaque = plaque;
            Km = kmDepart;
        }

        public void Entretenir()
        {
            Console.WriteLine($"Entretien de la voiture avec la plaque {Plaque} effectué");
        }

        public override void Decrire()
        {
            base.Decrire();
            Console.WriteLine($"Plaque : {Plaque}");
            Console.WriteLine($"Km(s) : {Km}");
            Console.WriteLine($"Prix par Km : {PrixKm}");
        }

        public double Retourner(DateTime dateDebut, DateTime dateFin, int km)
        {
            if (dateFin < dateDebut)
                return 0;

            if (km <= 0)
                return 0;

            Km += km;

            double total = CalculerPrix(dateDebut, dateFin);
            Console.WriteLine($"Cout pour les jours de location : {total}");
            Console.WriteLine($"Cout pour les kms effectué : {km * PrixKm}");

            total += km * PrixKm;

            return Math.Round(total, 2, MidpointRounding.AwayFromZero);
        }
    }
}
