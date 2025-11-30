using Filmify.Models;
using Filmify.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.Common;
using System.Security.Claims;
using static Filmify.Models.FavoritosViewModel;

namespace Filmify.Controllers
{
    public class FavoritosController : Controller
    {
        private readonly IRepositorioFavoritos repositorioFavoritos;
        private readonly IRepositorioUsuarios repositorioUsuarios;

        public FavoritosController(IRepositorioFavoritos repositorioFavoritos, IRepositorioUsuarios repositorioUsuarios)
        {
            this.repositorioFavoritos = repositorioFavoritos;
            this.repositorioUsuarios = repositorioUsuarios;
        }

        [HttpGet]
        public IActionResult Crear() {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Borrar(int medioId)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para añadir favoritos.";
                return RedirectToAction("Login", "Usuarios");
            }
            var usuarioId = int.Parse(usuarioIdString);
            var favorito = repositorioFavoritos.ObtenerPorMedioId(usuarioId, medioId);

            if(favorito == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await repositorioFavoritos.Borrar(usuarioId, medioId);
            TempData["MensajeConfirmacion"] = "Medio eliminado de favoritos.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Favorito favorito, int medioId)
        {

            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para añadir favoritos.";
                return RedirectToAction("Login", "Usuarios");
            }
            int usuarioId = int.Parse(usuarioIdString);
            if (usuarioId == null)
            {
            
                TempData["MensajeError"] = "Debes iniciar sesión o crear una cuenta para agregar favoritos.";
                return RedirectToAction("Login", "Usuarios");
            }

            if (!ModelState.IsValid)
                return View(favorito);

            try
            {
                favorito.UsuarioId = usuarioId;
                favorito.MedioId = medioId;
                var yaExisteFavorito = await repositorioFavoritos.Existe(medioId, usuarioId);

                if (yaExisteFavorito)
                {
                    TempData["MensajeError"] = "Ya has agregado este medio a Favoritos";
                    return RedirectToAction("Index", "Home");
                }

                await repositorioFavoritos.Crear(favorito);

                TempData["MensajeConfirmacion"] = "¡Agregado a tus favoritos exitosamente!";
            }
            catch (Exception ex)
            {

                TempData["MensajeError"] = "Ocurrió un error al intentar agregar a favoritos. Intenta de nuevo.";
            }
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Index()
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para añadir favoritos.";
                return RedirectToAction("Login", "Usuarios");
            }
            int usuarioId = int.Parse(usuarioIdString);
            var vm = new FavoritosIndexViewModel
            {
                PeliculasFavoritas = await repositorioFavoritos.ObtenerPelisFavs(usuarioId),
                SeriesFavoritas = await repositorioFavoritos.ObtenerSeriesFavs(usuarioId)
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> OrdenarPeliculas([FromBody] int[] idsMedios)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para añadir favoritos.";
                return RedirectToAction("Login", "Usuarios");
            }
            int usuarioId = int.Parse(usuarioIdString);

            var favoritos = await repositorioFavoritos.Obtener(usuarioId);


            var idsMediosPertenecientes = favoritos.Select(x => x.MedioId).ToList();

            var idsNoPertenecen = idsMedios.Except(idsMediosPertenecientes).ToList();

            if (idsNoPertenecen.Count > 0)
            {
                return Forbid();
            }


            var favoritosOrdenados = idsMedios.Select((valor, indice) =>
                new Favorito()
                {
                    UsuarioId = usuarioId, 
                    MedioId = valor,       
                    Orden = indice + 1
                }).AsEnumerable();

            await repositorioFavoritos.Ordenar(favoritosOrdenados);

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> OrdenarSeries([FromBody] int[] idsMedios)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para añadir favoritos.";
                return RedirectToAction("Login", "Usuarios");
            }
            int usuarioId = int.Parse(usuarioIdString);

            var favoritosOrdenados = idsMedios.Select((medioId, indice) =>
                new Favorito()
                {
                    UsuarioId = usuarioId,
                    MedioId = medioId,
                    Orden = indice + 1
                }).AsEnumerable();

            await repositorioFavoritos.Ordenar(favoritosOrdenados);

            return Ok();
        }
    }




}
