// See https://aka.ms/new-console-template for more information

using FQ25L069_GestionDeBiens;

//double d = 0.0625;

//Console.WriteLine(Math.Round(d, 0)); // 0
//Console.WriteLine(Math.Round(d, 1)); // 0.1
//Console.WriteLine(Math.Round(d, 2)); // 0.6
//Console.WriteLine(Math.Round(d, 3)); // 0.62 'ToEven par défaut'
//Console.WriteLine(Math.Round(d, 3, MidpointRounding.AwayFromZero)); // 0.63


//DateTime dateDebut = new DateTime(2025, 12, 12, 11, 51, 0);
//DateTime dateFin = new DateTime(2025, 12, 14, 23, 51, 0);
//TimeSpan timeSpan = dateFin - dateDebut;

//Console.WriteLine($"Nombre de jours total : {timeSpan.TotalDays}");
//Console.WriteLine($"Nombre de jours total arrondi (ToEven par défaut) : {Math.Round(timeSpan.TotalDays, 0)}");
//Console.WriteLine($"Nombre de jours total arrondi (AwayFromZero) : {Math.Round(timeSpan.TotalDays, 0, MidpointRounding.AwayFromZero)}");

//Bien bien = new Bien()
//{
//    Nom = "Mon bien",
//    Description = "C'est le bien que je veux partager",
//    PrixParJour = 1
//};


//bien.Decrire();

//Console.WriteLine(bien.CalculerPrix(new DateTime(2025, 12, 12, 11, 51, 0), new DateTime(2025, 12, 14, 23, 51, 0)));


//Voiture voiture = new Voiture("1-ABC-123", 52036)
//{
//    Nom = "Titine",
//    Description = "Renault Tiguan 5 places",
//    PrixParJour = 25.75
//};

//voiture.Decrire();
//voiture.Entretenir();
//Console.WriteLine();
//double cout = voiture.Retourner(DateTime.Now, DateTime.Now.AddDays(2), 50);
//Console.WriteLine($"Cout de la location : {cout:C}");
//voiture.Decrire();

// Polymorphisme d'héritage
//Bien bien = new Appartement() //Conversion implicite
//{
//    Nom = "Le petite sirène",
//    Description = "Petit appartement avec vue sur mer et pas n'importe laquelle... celle du chnord",
//    PrixParJour = 125.89,
//    Adresse = "Chemin de la plage, 66 à Knokke le zout",
//    NbreChambre = 5
//};

//Appartement appartement = (Appartement)bien; //Conversion explicite

//bien.Decrire();
//double cout = appartement.Retourner(DateTime.Now, DateTime.Now.AddDays(2), true);

//Console.WriteLine($"Cout locatif : {cout}");


List<Bien> biens = new List<Bien>();
biens.Add(new Appartement() {  Nom = "Le petite sirène", Description = "Petit appartement avec vue sur mer et pas n'importe laquelle... celle du chnord",    PrixParJour = 125.89,    Adresse = "Chemin de la plage, 66 à Knokke le zout",    NbreChambre = 5});
biens.Add(new Voiture("1-ABC-123", 52036) { Nom = "Titine", Description = "Renault Tiguan 5 places", PrixParJour = 25.75 });


foreach (Bien bien in biens)
{
    bien.Decrire();
    //if (bien is Voiture)
    //{
    //    Voiture v = (Voiture)bien;
    //    v.Entretenir();
    //}

    if (bien is Voiture v)
    {
        v.Entretenir();
    }

    Console.WriteLine();
    Console.WriteLine(new string('-', 50));
    Console.WriteLine();

}