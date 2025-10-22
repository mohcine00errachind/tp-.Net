using System;

public abstract class ObjetPostal
{
    
    protected string nomDestinataire;
    protected string adresseDestinataire;
    protected int codePostal;
    protected string villeDestination;
    protected bool recommande;

    public ObjetPostal(string nomDestinataire, string adresseDestinataire, int codePostal, string villeDestination, bool recommande)
    {
        this.nomDestinataire = nomDestinataire;
        this.adresseDestinataire = adresseDestinataire;
        this.codePostal = codePostal;
        this.villeDestination = villeDestination;
        this.recommande = recommande;
    }

    
    public abstract double Prix();

    
    public virtual void Afficher()
    {
        Console.WriteLine("=== Informations Objet Postal ===");
        Console.WriteLine($"Destinataire : {nomDestinataire}");
        Console.WriteLine($"Adresse : {adresseDestinataire}, {codePostal} {villeDestination}");
        Console.WriteLine($"Recommandé : {(recommande ? "Oui" : "Non")}");
    }
}
public class Lettre : ObjetPostal
{
    private bool urgence;

    
    public Lettre(string nomDestinataire, string adresseDestinataire, int codePostal, string villeDestination, bool recommande, bool urgence)
        : base(nomDestinataire, adresseDestinataire, codePostal, villeDestination, recommande)
    {
        this.urgence = urgence;
    }

    
    public override double Prix()
    {
        double prix = 0.53;

        if (recommande)
            prix += 1.5;

        if (urgence)
            prix += 0.6;

        return prix;
    }

    
    public override void Afficher()
    {
        base.Afficher();
        Console.WriteLine($"Type : Lettre");
        Console.WriteLine($"Urgence : {(urgence ? "Oui" : "Non")}");
        Console.WriteLine($"Prix d'affranchissement : {Prix():0.00} €\n");
    }
}
public class Colis : ObjetPostal
{
    private double poids; 

    
    public Colis(string nomDestinataire, string adresseDestinataire, int codePostal, string villeDestination, bool recommande, double poids)
        : base(nomDestinataire, adresseDestinataire, codePostal, villeDestination, recommande)
    {
        this.poids = poids;
    }

    
    public override double Prix()
    {
        double prix = 0.8 * (poids / 100); 

        if (recommande)
            prix += 3.0;

        return prix;
    }

    public override void Afficher()
    {
        base.Afficher();
        Console.WriteLine($"Type : Colis");
        Console.WriteLine($"Poids : {poids} g");
        Console.WriteLine($"Prix d'affranchissement : {Prix():0.00} €\n");
    }
    static void Main(string[] args)
    {
        int choix;

        do
        {
            Console.WriteLine("=== MENU OBJET POSTAL ===");
            Console.WriteLine("1. Envoyer une lettre");
            Console.WriteLine("2. Envoyer un colis");
            Console.WriteLine("0. Quitter");
            Console.Write("Votre choix : ");
            choix = int.Parse(Console.ReadLine());
            Console.WriteLine();

            ObjetPostal objet = null;

            switch (choix)
            {
                case 1:
                    Console.Write("Nom du destinataire : ");
                    string nomL = Console.ReadLine();
                    Console.Write("Adresse : ");
                    string adresseL = Console.ReadLine();
                    Console.Write("Code postal : ");
                    int codeL = int.Parse(Console.ReadLine());
                    Console.Write("Ville : ");
                    string villeL = Console.ReadLine();
                    Console.Write("Recommandé ? (o/n) : ");
                    bool recL = Console.ReadLine().ToLower() == "o";
                    Console.Write("Urgent ? (o/n) : ");
                    bool urg = Console.ReadLine().ToLower() == "o";

                    objet = new Lettre(nomL, adresseL, codeL, villeL, recL, urg);
                    break;

                case 2:
                    Console.Write("Nom du destinataire : ");
                    string nomC = Console.ReadLine();
                    Console.Write("Adresse : ");
                    string adresseC = Console.ReadLine();
                    Console.Write("Code postal : ");
                    int codeC = int.Parse(Console.ReadLine());
                    Console.Write("Ville : ");
                    string villeC = Console.ReadLine();
                    Console.Write("Recommandé ? (o/n) : ");
                    bool recC = Console.ReadLine().ToLower() == "o";
                    Console.Write("Poids du colis (en grammes) : ");
                    double poids = double.Parse(Console.ReadLine());

                    objet = new Colis(nomC, adresseC, codeC, villeC, recC, poids);
                    break;
            }

            if (objet != null)
            {
                Console.WriteLine();
                objet.Afficher();
            }

        } while (choix != 0);

        Console.WriteLine("Programme terminé.");
    }
}
