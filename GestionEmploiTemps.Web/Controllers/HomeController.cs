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

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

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

            vm.NbEnseignants = await CompterElements(client, "api/Enseignant");
            vm.NbSalles = await CompterElements(client, "api/Salle");
            vm.NbMatieres = await CompterElements(client, "api/Matiere");
            vm.NbSeances = await CompterElements(client, "api/Seance");

            return View(vm);
        }

        // Récupère une liste depuis l'API et retourne son nombre d'éléments
        private async Task<int> CompterElements(HttpClient client, string url)
        {
            try
            {
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return 0;
                }

                var json = await response.Content.ReadAsStringAsync();

                var liste = JsonSerializer.Deserialize<List<object>>(json, JsonOptions);

                return liste?.Count ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}