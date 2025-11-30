using Filmify.Models;
using Filmify.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Filmify.Controllers
{
    public class ComentariosController : Controller
    {
        private readonly IRepositorioComentarios repositorioComentarios;
        private readonly IRepositorioResenas repositorioResenas;

        public ComentariosController(IRepositorioComentarios repositorioComentarios, IRepositorioResenas repositorioResenas)
        {
            this.repositorioComentarios = repositorioComentarios;
            this.repositorioResenas = repositorioResenas;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Editar(int comentarioId)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int usuarioId = int.Parse(usuarioIdString);

            var comentario = await repositorioComentarios.ObtenerPorId(comentarioId);

            var modelo = new Comentario
            {
                ComentarioId = comentarioId,
                TextoComentario = comentario.TextoComentario,

            };

            return View(modelo);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Editar(Comentario comentario)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int usuarioId = int.Parse(usuarioIdString);

            await repositorioComentarios.Actualizar(comentario.ComentarioId, comentario.TextoComentario);

            var resena = await repositorioResenas.ObtenerResenasPorId(comentario.ResenaId);

            return NoContent();


        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Crear(int resenaId, string textoComentario)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int usuarioId = int.Parse(usuarioIdString);
            var resena = await repositorioResenas.ObtenerResenasPorId(resenaId);

            if (string.IsNullOrWhiteSpace(textoComentario))
            {
                TempData["MensajeAlerta"] = "El comentario no puede estar vacío.";
                return RedirectToAction("Detalles", "Medios", new { id = resena.MedioId });
            }

            var comentario = new Comentario
            {
                ResenaId = resenaId,
                UsuarioId = usuarioId,
                TextoComentario = textoComentario,
            };

            await repositorioComentarios.Crear(comentario);

            TempData["MensajeExito"] = "Comentario publicado.";
            return RedirectToAction("Detalles", "Medios", new { id = resena.MedioId });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Borrar(int comentarioId)
        {
            var usuarioIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int usuarioId = int.Parse(usuarioIdString);

            var comentario = await repositorioComentarios.ObtenerPorId(comentarioId);

            if (comentario == null || comentario.UsuarioId != usuarioId)
            {
                TempData["MensajeError"] = "No tienes permiso para eliminar este comentario.";
                return RedirectToAction("Index", "Home");
            }
            var resenaId = comentario.ResenaId;
            var resena = await repositorioResenas.ObtenerResenasPorId(resenaId);

            await repositorioComentarios.Borrar(comentarioId);

            TempData["Mensaje"] = "Comentario eliminado.";
            return RedirectToAction("Detalles", "Medios", new { id = resena.MedioId });
        }
    }
}
