using GestionEmploiTemps.Web.Models;
using GestionEmploiTemps.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace GestionEmploiTemps.Web.Controllers
{
    public class SeanceController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SeanceController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private async Task<T> Load<T>(HttpClient client, string url, JsonSerializerOptions options)
        {
            var res = await client.GetAsync(url);
            var json = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, options) ?? Activator.CreateInstance<T>();
        }

        //INDEX 
        public async Task<IActionResult> Index()
        {
            var vm = new SeanceVM();
            var client = _httpClientFactory.CreateClient("API");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var seancesRes = await client.GetAsync("api/Seance");
            if (seancesRes.IsSuccessStatusCode)
            {
                var json = await seancesRes.Content.ReadAsStringAsync();
                vm.Seances = JsonSerializer.Deserialize<List<Seance>>(json, options) ?? new();
            }

            vm.Enseignants = await Load<List<Enseignant>>(client, "api/Enseignant", options);
            vm.Matieres = await Load<List<Matiere>>(client, "api/Matiere", options);
            vm.Salles = await Load<List<Salle>>(client, "api/Salle", options);
            vm.Creneaux = await Load<List<Creneau>>(client, "api/Creneau", options);
            vm.Parcours = await Load<List<Parcours>>(client, "api/Parcours", options);

            return View(vm);
        }

        //CREATE 
        [HttpPost]
        public async Task<IActionResult> Create(SeanceVM vm)  
        {
            var s = vm.NouvelleSeance;  

            var client = _httpClientFactory.CreateClient("API");

            try
            {
                var json = JsonSerializer.Serialize(s);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("api/Seance", content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    TempData["Success"] = "Séance ajoutée avec succès";
                else
                    TempData["Error"] = result;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur serveur : {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        //  EDIT GET 
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vm = new SeanceVM();
            var client = _httpClientFactory.CreateClient("API");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                var res = await client.GetAsync($"api/Seance/{id}");

                if (!res.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Séance introuvable";
                    return RedirectToAction("Index");
                }

                var json = await res.Content.ReadAsStringAsync();
                vm.NouvelleSeance = JsonSerializer.Deserialize<Seance>(json, options) ?? new Seance();

                vm.Enseignants = await Load<List<Enseignant>>(client, "api/Enseignant", options);
                vm.Matieres = await Load<List<Matiere>>(client, "api/Matiere", options);
                vm.Salles = await Load<List<Salle>>(client, "api/Salle", options);
                vm.Creneaux = await Load<List<Creneau>>(client, "api/Creneau", options);
                vm.Parcours = await Load<List<Parcours>>(client, "api/Parcours", options);

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        //  EDIT POST 
        [HttpPost]
        public async Task<IActionResult> Edit(SeanceVM vm)  
        {
            var s = vm.NouvelleSeance;  

            var client = _httpClientFactory.CreateClient("API");

            try
            {
                var json = JsonSerializer.Serialize(s);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var res = await client.PutAsync($"api/Seance/{s.IdSeance}", content);
                var result = await res.Content.ReadAsStringAsync();

                if (res.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Séance modifiée";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = result;
                return RedirectToAction("Edit", new { id = s.IdSeance });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Edit", new { id = s.IdSeance });
            }
        }

        // DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("API");

            try
            {
                var response = await client.DeleteAsync($"api/Seance/{id}");

                if (response.IsSuccessStatusCode)
                    TempData["Success"] = "Séance supprimée";
                else
                    TempData["Error"] = "Erreur suppression";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}