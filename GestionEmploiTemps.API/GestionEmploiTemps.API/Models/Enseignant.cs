using System.ComponentModel.DataAnnotations;

namespace GestionEmploiTemps.API.Models
{
    public class Enseignant
    {
        [Key]
        public int IdEns { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? Telephone { get; set; }

        // Relations → pas obligatoires au POST
        public List<Enseigner>? Enseignements { get; set; }

        public List<Seance>? Seances { get; set; }
    }
}