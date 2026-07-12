namespace GestionEmploiTemps.Web.Models.ViewModels
{
    public class EmploiDuTempsVM
    {
        // Pour le dropdown de sélection
        public List<Parcours> ListeParcours { get; set; } = new();

        public int? IdParcoursSelectionne { get; set; }

        public string NomParcoursSelectionne { get; set; } = string.Empty;

        public string NomNiveauSelectionne { get; set; } = string.Empty;

        // Jours affichés en colonnes (dans l'ordre)
        public List<string> Jours { get; set; } = new()
        {
            "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi"
        };

        // Créneaux affichés en lignes (dans l'ordre, sans doublon)
        public List<Creneau> Creneaux { get; set; } = new();

        // Séances du parcours sélectionné
        public List<Seance> Seances { get; set; } = new();

        // Aide pour retrouver la séance d'un jour/créneau donné
        public Seance? GetSeance(string jour, int idCreneau)
        {
            return Seances.FirstOrDefault(s =>
                s.Creneau != null &&
                s.Creneau.Jour == jour &&
                s.IdCreneau == idCreneau);
        }
    }
}
