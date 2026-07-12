namespace GestionEmploiTemps.Web.Models
{
    public class Enseignant
    {
        public int IdEns { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Prenom { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Telephone { get; set; }
    }
}