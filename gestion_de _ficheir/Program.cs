using gestion_de_fichier;

class Program
{
    static void Main(string[] args)
    {
        using (Bibliotheque biblio = new Bibliotheque())
        {
            bool continuer = true;

            while (continuer)
            {
                Console.WriteLine("\n=============== SYSTEME DE GESTION DE BIBLIOTHEQUE ================");
                Console.WriteLine("1. Ajouter un nouveau document");
                Console.WriteLine("2. Afficher tous les documents");
                Console.WriteLine("3. Rechercher un document (par titre ou auteur)");
                Console.WriteLine("4. Supprimer un document");
                Console.WriteLine("5. Sauvegarder la bibliotheque");
                Console.WriteLine("6. Charger une bibliotheque");
                Console.WriteLine("7. Quitter l'application");
                Console.WriteLine("====================================================================");
                Console.Write("Veuillez saisir votre choix : ");
                
                string choix = Console.ReadLine();
                try
                {
                    switch (choix)
                    {
                        case "1":
                            AjouterDocument(biblio);
                            break;
                        case "2":
                            biblio.AfficherTous();
                            break;
                        case "3":
                            RechercherDocument(biblio);
                            break;
                        case "4":
                            SupprimerDocument(biblio);
                            break;
                        case "5":
                            SauvegarderBibliotheque(biblio);
                            break;
                        case "6":
                            ChargerBibliotheque(biblio);
                            break;
                        case "7":
                            continuer = false;
                            Console.WriteLine("\nMerci d'avoir utilise le systeme. A bientot !");
                            break;
                        default:
                            Console.WriteLine("\nOption invalide. Veuillez choisir un numero entre 1 et 7.");
                            break;
                    }
                }
                catch (DocumentNonTrouveException e)
                {
                    Console.WriteLine($"\n[ERREUR] {e.Message}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\n[ERREUR SYSTEME] {e.Message}");
                }
            }
        }
        
        Console.WriteLine("\nFermeture du programme. Appuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
    
    static void AjouterDocument(Bibliotheque biblio)
    {
        Console.WriteLine("\n--- Ajout d'un nouveau document ---");
        Console.WriteLine("Veuillez selectionner le type de document :");
        Console.WriteLine("1. Livre");
        Console.WriteLine("2. Magazine");
        Console.WriteLine("3. Document PDF");
        Console.Write("Votre choix : ");
        string type = Console.ReadLine();
        
        Console.Write("Titre du document : ");
        string titre = Console.ReadLine();
        Console.Write("Nom de l'auteur : ");
        string auteur = Console.ReadLine();
        Console.Write("Annee de publication : ");
        int annee = int.Parse(Console.ReadLine());

        Document doc = null;

        switch (type)
        {
            case "1":
                Console.Write("Nombre de pages : ");
                int pages = int.Parse(Console.ReadLine());
                doc = new Livre(titre, auteur, annee, pages);
                break;
            case "2":
                Console.Write("Numero du magazine : ");
                int numero = int.Parse(Console.ReadLine());
                doc = new Magazine(titre, auteur, annee, numero);
                break;
            case "3":
                Console.Write("Taille du fichier (en Mo) : ");
                int taille = int.Parse(Console.ReadLine());
                doc = new DocumentPDF(titre, auteur, annee, taille);
                break;
        }

        if (doc != null)
        {
            biblio.AjouterDocument(doc);
            Console.WriteLine("\nDocument ajoute avec succes a la bibliotheque !");
        }
        else
        {
            Console.WriteLine("\nEchec de l'ajout du document.");
        }
    }

    static void RechercherDocument(Bibliotheque biblio)
    {
        Console.Write("\nEntrez le mot-cle a rechercher (titre ou auteur) : ");
        string motCle = Console.ReadLine();
        biblio.RechercherDocument(motCle);
    }
    
    static void SupprimerDocument(Bibliotheque biblio)
    {
        Console.Write("\nEntrez l'identifiant (ID) du document a supprimer : ");
        Guid id = Guid.Parse(Console.ReadLine());
        biblio.SupprimerDocument(id);
    }
    
    static void SauvegarderBibliotheque(Bibliotheque biblio)
    {
        Console.Write("\nChemin du fichier de sauvegarde (ex: C:\\Documents\\Bibliotheque.txt) : ");
        string fichier = Console.ReadLine();
        biblio.Sauvegarder(fichier);
    }
    
    static void ChargerBibliotheque(Bibliotheque biblio)
    {
        Console.Write("\nChemin du fichier a charger : ");
        string fichier = Console.ReadLine();
        biblio.Charger(fichier);
    }
}