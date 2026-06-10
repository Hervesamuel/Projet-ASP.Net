using GestionEmploiTemps.Web.Models;
using GestionEmploiTemps.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace GestionEmploiTemps.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(
            ILogger<HomeController> logger,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardVM();
            var client = _httpClientFactory.CreateClient("API");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            try
            {
                // Enseignants
                var ensRes = await client.GetAsync("api/Enseignant");
                if (ensRes.IsSuccessStatusCode)
                {
                    var json = await ensRes.Content.ReadAsStringAsync();
                    var list = JsonSerializer.Deserialize<List<object>>(json, options) ?? new();
                    vm.NombreEnseignants = list.Count;
                }

                // Salles
                var salleRes = await client.GetAsync("api/Salle");
                if (salleRes.IsSuccessStatusCode)
                {
                    var json = await salleRes.Content.ReadAsStringAsync();
                    var list = JsonSerializer.Deserialize<List<object>>(json, options) ?? new();
                    vm.NombreSalles = list.Count;
                }

                // Matieres
                var matRes = await client.GetAsync("api/Matiere");
                if (matRes.IsSuccessStatusCode)
                {
                    var json = await matRes.Content.ReadAsStringAsync();
                    var list = JsonSerializer.Deserialize<List<object>>(json, options) ?? new();
                    vm.NombreMatieres = list.Count;
                }

                // Séances
                var seanceRes = await client.GetAsync("api/Seance");
                if (seanceRes.IsSuccessStatusCode)
                {
                    var json = await seanceRes.Content.ReadAsStringAsync();
                    var list = JsonSerializer.Deserialize<List<object>>(json, options) ?? new();
                    vm.NombreSeances = list.Count;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur chargement dashboard");
            }

            return View(vm);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}