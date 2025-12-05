namespace gestion_de_fichier;

public class Livre : Document
{
    public int NombrePages { get; set; }
    public string Lv = "Livre";
    
    public Livre(string titre, string auteur, int annee, int nombrePages) 
        : base(titre, auteur, annee)
    {
        NombrePages = nombrePages;
    }
    
    public override void AfficherDetails()
    {
        Console.WriteLine($"[{Lv}] {Titre} - {Auteur} ({Annee}) - {NombrePages} pages - ID {Id}");
    }

    public override string ToCSV()
    {
        return $"{Lv}|{Id}|{Titre}|{Auteur}|{Annee}|{NombrePages}";
    }
}