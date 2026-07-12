using GestionEmploiTemps.Web.Models;
using GestionEmploiTemps.Web.Models.ViewModels;
using GestionEmploiTemps.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GestionEmploiTemps.Web.Controllers
{
    public class EmploiDuTempsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public EmploiDuTempsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET : /EmploiDuTemps?idParcours=3
        public async Task<IActionResult> Index(int? idParcours)
        {
            var vm = await BuildViewModel(idParcours);
            return View(vm);
        }

        // GET : /EmploiDuTemps/ExportPdf?idParcours=3
        [HttpGet]
        public async Task<IActionResult> ExportPdf(int idParcours)
        {
            var vm = await BuildViewModel(idParcours);

            if (vm.IdParcoursSelectionne == null)
            {
                return NotFound("Parcours introuvable.");
            }

            var pdfBytes = EmploiDuTempsPdfService.Generer(vm);

            var nomFichier =
                $"EmploiDuTemps_{vm.NomParcoursSelectionne}.pdf"
                    .Replace(" ", "_");

            return File(pdfBytes, "application/pdf", nomFichier);
        }

        // Construit le ViewModel commun à l'affichage web et au PDF
        private async Task<EmploiDuTempsVM> BuildViewModel(int? idParcours)
        {
            var vm = new EmploiDuTempsVM();
            var client = _httpClientFactory.CreateClient("API");

            // Liste des parcours (pour le dropdown)
            var parcoursRes = await client.GetAsync("api/Parcours");
            if (parcoursRes.IsSuccessStatusCode)
            {
                var json = await parcoursRes.Content.ReadAsStringAsync();
                vm.ListeParcours =
                    JsonSerializer.Deserialize<List<Parcours>>(json, JsonOptions)
                    ?? new();
            }

            // Parcours sélectionné : celui demandé, sinon le premier de la liste
            var parcoursChoisi = idParcours.HasValue
                ? vm.ListeParcours.FirstOrDefault(p => p.IdParcours == idParcours.Value)
                : vm.ListeParcours.FirstOrDefault();

            if (parcoursChoisi != null)
            {
                vm.IdParcoursSelectionne = parcoursChoisi.IdParcours;
                vm.NomParcoursSelectionne = parcoursChoisi.Nom;
                vm.NomNiveauSelectionne = parcoursChoisi.NomNiveau;
            }

            // Créneaux (pour les lignes du tableau)
            var creneauxRes = await client.GetAsync("api/Creneau");
            if (creneauxRes.IsSuccessStatusCode)
            {
                var json = await creneauxRes.Content.ReadAsStringAsync();
                vm.Creneaux =
                    (JsonSerializer.Deserialize<List<Creneau>>(json, JsonOptions) ?? new())
                    .OrderBy(c => c.HeureDebut)
                    .ToList();
            }

            // Séances du parcours sélectionné
            if (vm.IdParcoursSelectionne != null)
            {
                var seancesRes = await client.GetAsync("api/Seance");
                if (seancesRes.IsSuccessStatusCode)
                {
                    var json = await seancesRes.Content.ReadAsStringAsync();
                    var toutesLesSeances =
                        JsonSerializer.Deserialize<List<Seance>>(json, JsonOptions) ?? new();

                    vm.Seances = toutesLesSeances
                        .Where(s => s.IdParcours == vm.IdParcoursSelectionne)
                        .ToList();
                }
            }

            return vm;
        }
    }
}
