using Filmify.Models;
using Filmify.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Filmify.Controllers
{
    public class ResenasController : Controller
    {
        private readonly IRepositorioResenas repositorioResenas;
        private readonly IRepositorioMedios repositorioMedios;
        private readonly IRepositorioComentarios repositorioComentarios;

        public ResenasController(IRepositorioResenas repositorioResenas, IRepositorioMedios repositorioMedios, IRepositorioComentarios repositorioComentarios)
        {
            this.repositorioResenas = repositorioResenas;
            this.repositorioMedios = repositorioMedios;
            this.repositorioComentarios = repositorioComentarios;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Crear(int medioId)
        {
            var medio = await repositorioMedios.ObtenerPorId(medioId);
            var resena = await repositorioResenas.ObtenerCalificacionPromedio(medioId);

            if (medio == null)
            {
                return NotFound(); 
            }
            var modelo = new CrearResenaViewModel
            {
                MedioId = medio.MedioId,
                TituloMedio = medio.Titulo,
                PosterUrl = medio.PosterUrl,
                AnioLanzamiento = medio.FechaEstreno.Year,
                Sinopsis = medio.Sinopsis,

                Calificacion = resena.Calificacion,
                Texto = string.Empty
            };

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int resenaId) // Solo necesitamos el ResenaId
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para editar reseñas.";
                return RedirectToAction("Login", "Usuarios");
            }
            int usuarioId = int.Parse(usuarioIdString);

            var resena = await repositorioResenas.ObtenerResenasPorUsuarioyResenaId(usuarioId, resenaId);

            if (resena == null) { return NotFound(); }

            var medio = await repositorioMedios.ObtenerPorId(resena.MedioId);

            var modelo = new CrearResenaViewModel
            {
                TituloMedio = medio.Titulo,
                PosterUrl = medio.PosterUrl,
                AnioLanzamiento = medio.FechaEstreno.Year,

                ResenaId = resena.ResenaId,
                MedioId = resena.MedioId,
                Texto = resena.Texto,
                Calificacion = resena.Calificacion
            };

            return View(modelo);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(CrearResenaViewModel resena, string returnUrl = null)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int usuarioId = int.Parse(usuarioIdString);

            if (!ModelState.IsValid)
            {
                var medio = await repositorioMedios.ObtenerPorId(resena.MedioId);
                if (medio != null)
                {
                    resena.TituloMedio = medio.Titulo;
                    resena.PosterUrl = medio.PosterUrl;
                }
                return View(resena);
            }

            var resenaExistente = await repositorioResenas.ObtenerResenasPorUsuarioyResenaId(usuarioId, resena.ResenaId);

            if (resenaExistente == null)
            {
                return NotFound();
            }

            await repositorioResenas.Actualizar(usuarioId, resena.ResenaId, resena.Calificacion, resena.Texto);

            TempData["MensajeExito"] = "Reseña actualizada correctamente.";
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl); 
            }
            return RedirectToAction("Perfil", "Usuarios");
        }

        [HttpPost]
        public async Task<IActionResult> Borrar(int resenaId, string returnUrl = null)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioIdString))
            {
                TempData["MensajeError"] = "Debes iniciar sesión para borrar reseñas.";
                return RedirectToAction("Login", "Usuarios");
            }
            var usuarioId = int.Parse(usuarioIdString);

            var resena = await repositorioResenas.ObtenerResenasPorUsuarioyResenaId(usuarioId, resenaId);

            if (resena == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await repositorioResenas.Borrar(usuarioId, resenaId);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Perfil", "Usuarios");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Crear(CrearResenaViewModel resena)
        {

            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(usuarioIdString, out int usuarioId))
            {
                var medio = await repositorioMedios.ObtenerPorId(resena.MedioId);

                    resena.TituloMedio = medio.Titulo;
                    resena.PosterUrl = medio.PosterUrl;
                    resena.Sinopsis = medio.Sinopsis;
                    resena.UsuarioId = usuarioId;


                await repositorioResenas.Crear(resena);

                TempData["MensajeConfirmacion"] = "Reseña creada correctamente.";
                return RedirectToAction("Detalles", "Medios", new { id = resena.MedioId });

            }
            else
            {
                return Unauthorized();
            }

        }
    }
}
