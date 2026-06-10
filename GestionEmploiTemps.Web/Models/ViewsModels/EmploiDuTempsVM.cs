using GestionEmploiTemps.Web.Models;

namespace GestionEmploiTemps.Web.Models.ViewModels
{
    public class EmploiDuTempsVM
    {
        // Filtres sélectionnés
        public int? IdParcoursSelectionne { get; set; }
        public int? IdNiveauSelectionne { get; set; }

        // Dropdowns
        public List<Parcours> Parcours { get; set; } = new();
        public List<Niveau> Niveaux { get; set; } = new();

        // Données organisées : Jour → Créneau → Séance
        // ex: "Lundi" → "08:00-10:00" → Seance
        public Dictionary<string, Dictionary<string, Seance>> Grille { get; set; } = new();

        // Tous les créneaux (pour les lignes du tableau)
        public List<Creneau> Creneaux { get; set; } = new();

        // Jours de la semaine (colonnes)
        public List<string> Jours { get; set; } = new()
        {
            "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi"
        };
    }
}