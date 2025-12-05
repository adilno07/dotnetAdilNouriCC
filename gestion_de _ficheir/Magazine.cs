namespace gestion_de_fichier;

public class Magazine : Document
{
    public int Numero { get; set; }
    public string Mg = "Magazine";
    
    public Magazine(string titre, string auteur, int annee, int numero) 
        : base(titre, auteur, annee)
    {
        Numero = numero;
    }
    
    public override void AfficherDetails()
    {
        Console.WriteLine($"[{Mg}] {Titre} - {Auteur} ({Annee}) - N: {Numero} - ID {Id}");
    }

    public override string ToCSV()
    {
        return $"{Mg}|{Id}|{Titre}|{Auteur}|{Annee}|{Numero}";
    }
}