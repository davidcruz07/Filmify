using System.Diagnostics;
using Filmify.Models;
using Filmify.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Filmify.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IRepositorioMedios repositorioMedios;

        public HomeController(ILogger<HomeController> logger, IRepositorioMedios repositorioMedios)
        {
            _logger = logger;
            this.repositorioMedios = repositorioMedios;
        }

        public async Task<IActionResult> Index()
        {
            var peliculas = await repositorioMedios.ObtenerPeliculas();
            var series = await repositorioMedios.ObtenerSeries();


            var modelo = new MediosIndexViewModel
            {
                Peliculas = peliculas.Take(8).ToList(),
                Series = series.Take(8).ToList()
            };

            return View(modelo);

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
