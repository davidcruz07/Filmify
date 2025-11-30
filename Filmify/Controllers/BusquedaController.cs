using Filmify.Models;
using Filmify.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Filmify.Controllers
{
    public class BusquedaController : Controller
    {
        private readonly IRepositorioMedios repositorioMedios;
        private readonly IRepositorioUsuarios repositorioUsuarios;

        public BusquedaController(IRepositorioMedios repositorioMedios, IRepositorioUsuarios repositorioUsuarios)
        {
            this.repositorioMedios = repositorioMedios;
            this.repositorioUsuarios = repositorioUsuarios;
        }

        public async Task<IActionResult> Index(string busqueda) {
            var usuarios = await repositorioUsuarios.Buscar(busqueda);
            var medios = await repositorioMedios.ObtenerMedios(busqueda);

            var modelo = new BusquedaViewModel
            {
                Busqueda = busqueda,
                Usuarios = usuarios,
                Medios = medios
            };

            return View(modelo);
        }
    }
}
