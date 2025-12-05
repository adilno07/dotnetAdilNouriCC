namespace gestion_de_fichier;

public class DocumentNonTrouveException : Exception
{
    public DocumentNonTrouveException(string message) : base(message)
    {
    }
}