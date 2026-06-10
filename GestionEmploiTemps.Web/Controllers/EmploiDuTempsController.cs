using GestionEmploiTemps.Web.Models;
using GestionEmploiTemps.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GestionEmploiTemps.Web.Controllers
{
    public class EmploiDuTempsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EmploiDuTempsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int? idNiveau, int? idParcours)
        {
            var vm = new EmploiDuTempsVM();
            var client = _httpClientFactory.CreateClient("API");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            //Charger Niveaux 
            var niveauRes = await client.GetAsync("api/Niveau");
            if (niveauRes.IsSuccessStatusCode)
            {
                var json = await niveauRes.Content.ReadAsStringAsync();
                vm.Niveaux = JsonSerializer.Deserialize<List<Niveau>>(json, options) ?? new();
            }

            // Charger Parcours (filtré par niveau si sélectionné)
            var parcoursUrl = idNiveau.HasValue
                ? $"api/Parcours?idNiveau={idNiveau}"
                : "api/Parcours";

            var parcoursRes = await client.GetAsync(parcoursUrl);
            if (parcoursRes.IsSuccessStatusCode)
            {
                var json = await parcoursRes.Content.ReadAsStringAsync();
                vm.Parcours = JsonSerializer.Deserialize<List<Parcours>>(json, options) ?? new();
            }

            // Charger Créneaux
            var crenRes = await client.GetAsync("api/Creneau");
            if (crenRes.IsSuccessStatusCode)
            {
                var json = await crenRes.Content.ReadAsStringAsync();
                vm.Creneaux = JsonSerializer.Deserialize<List<Creneau>>(json, options) ?? new();
            }

            //Sauvegarder filtres sélectionnés 
            vm.IdNiveauSelectionne = idNiveau;
            vm.IdParcoursSelectionne = idParcours;

            // Charger Séances si un parcours est sélectionné 
            if (idParcours.HasValue)
            {
                var seanceRes = await client.GetAsync("api/Seance");
                if (seanceRes.IsSuccessStatusCode)
                {
                    var json = await seanceRes.Content.ReadAsStringAsync();
                    var seances = JsonSerializer.Deserialize<List<Seance>>(json, options) ?? new();

                    // Filtrer par parcours
                    var filtrees = seances
                        .Where(s => s.IdParcours == idParcours.Value)
                        .ToList();

                    // Construire la grille Jour → Horaire → Séance
                    foreach (var seance in filtrees)
                    {
                        if (seance.Creneau == null) continue;

                        var jour = seance.Creneau.Jour;
                        var horaire = $"{seance.Creneau.HeureDebut} - {seance.Creneau.HeureFin}";

                        if (!vm.Grille.ContainsKey(jour))
                            vm.Grille[jour] = new Dictionary<string, Seance>();

                        vm.Grille[jour][horaire] = seance;
                    }
                }
            }

            return View(vm);
        }
    }
}