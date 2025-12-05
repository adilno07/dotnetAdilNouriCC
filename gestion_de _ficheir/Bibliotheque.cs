namespace gestion_de_fichier;

public class Bibliotheque : IDisposable
{
    private List<Document> _documents = new List<Document>();
    private bool _disposed = false;
    private FileStream logStream = null;

    public void AjouterDocument(Document document)
    {
        _documents.Add(document);
    }

    public void SupprimerDocument(Guid id)
    {
        foreach (var doc in _documents)
        {
            if (doc.Id == id)
            {
                _documents.Remove(doc);
                Console.WriteLine("Document supprime avec succes.");
                return;
            }
            else
            {
                throw new DocumentNonTrouveException($"Aucun document trouve avec l'ID : {id}");
            }
        }
    }

    public void RechercherDocument(string motCle)
    {
        List<Document> results = new List<Document>();
        foreach (var doc in _documents)
        {
            if (doc.Titre.Contains(motCle) || doc.Auteur.Contains(motCle))
            {
                results.Add(doc);
            }
        }
        
        if (results.Count == 0)
        {
            throw new DocumentNonTrouveException($"Aucun document ne correspond au mot-cle : {motCle}");
        }
        
        Console.WriteLine($"\n{results.Count} document(s) trouve(s) :");
        Console.WriteLine("--------------------------------------------");
        foreach (var doc in results)
        {
            doc.AfficherDetails();
        }
    }

    public void AfficherTous()
    {
        if (_documents.Count == 0)
        {
            Console.WriteLine("\nLa bibliotheque est actuellement vide.");
            return;
        }
        
        Console.WriteLine($"\nTotal : {_documents.Count} document(s) dans la bibliotheque :");
        Console.WriteLine("--------------------------------------------");
        foreach (var doc in _documents)
        {
            doc.AfficherDetails();
        }
    }

    public void Sauvegarder(string cheminFichier)
    {
        FileStream fs = null;
        StreamWriter writer = null;
        try
        {
            using (fs = new FileStream(cheminFichier, FileMode.Create))
            using (writer = new StreamWriter(fs))
            {
                foreach (var doc in _documents)
                {
                    writer.WriteLine(doc.ToCSV());
                }
            }
            Console.WriteLine($"Sauvegarde reussie dans le fichier : {cheminFichier}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Erreur d'entree/sortie lors de la sauvegarde : {ex.Message}");
        }
        finally
        {
            writer?.Dispose();
            fs?.Dispose();
        }
    }

    public void Charger(string cheminFichier)
    {
        FileStream fs = null;
        StreamReader reader = null;
        try
        {
            if (!File.Exists(cheminFichier))
            {
                throw new DocumentNonTrouveException($"Le fichier specifie est introuvable : {cheminFichier}");
            }

            _documents.Clear();
            using (fs = new FileStream(cheminFichier, FileMode.Open))
            using (reader = new StreamReader(fs))
            {
                string ligne;
                while ((ligne = reader.ReadLine()) != null)
                {
                    try
                    {
                        var parts = ligne.Split('|');
                        string type = parts[0];
                        Guid id = Guid.Parse(parts[1]);
                        string titre = parts[2];
                        string auteur = parts[3];
                        int annee = int.Parse(parts[4]);

                        Document doc = null;

                        switch (type)
                        {
                            case "Livre":
                                int nombrePages = int.Parse(parts[5]);
                                doc = new Livre(titre, auteur, annee, nombrePages);
                                break;
                            case "Magazine":
                                int numero = int.Parse(parts[5]);
                                doc = new Magazine(titre, auteur, annee, numero);
                                break;
                            case "PDF":
                                int tailleEnMo = int.Parse(parts[5]);
                                doc = new DocumentPDF(titre, auteur, annee, tailleEnMo);
                                break;
                            default:
                                Console.WriteLine($"Type de document non reconnu : {type}");
                                continue;
                        }

                        if (doc != null)
                        {
                            doc.Id = id;
                            _documents.Add(doc);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Ligne ignoree en raison d'une erreur de format : {e.Message}");
                    }
                }
            }

            Console.WriteLine($"Chargement termine : {_documents.Count} document(s) recupere(s) depuis {cheminFichier}");
        }
        catch (FileNotFoundException e)
        {
            Console.WriteLine($"Le fichier demande est introuvable : {e.Message}");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Impossible d'acceder au fichier : {e.Message}");
        }
        finally
        {
            reader?.Dispose();
            fs?.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                if (_documents != null)
                {
                    _documents.Clear();
                    _documents = null;
                }

                if (logStream != null)
                {
                    logStream.Dispose();
                    logStream = null;
                }
                
                Console.WriteLine("Ressources liberees avec succes.");
            }

            _disposed = true;
        }
    }

    ~Bibliotheque()
    {
        Dispose(false);
    }
}