namespace gestion_de_fichier;

public class DocumentPDF : Document
{
    public double TailleEnMo { get; set; }
    public string Pdf = "PDF";
    
    public DocumentPDF(string titre, string auteur, int annee, int tailleEnMo) 
        : base(titre, auteur, annee)
    {
        TailleEnMo = tailleEnMo;
    }
    
    public override void AfficherDetails()
    {
        Console.WriteLine($"[{Pdf}] {Titre} - {Auteur} ({Annee}) - {TailleEnMo} Mo - ID {Id}");
    }

    public override string ToCSV()
    {
        return $"{Pdf}|{Id}|{Titre}|{Auteur}|{Annee}|{TailleEnMo}";
    }
}