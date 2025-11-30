using AspNetCoreGeneratedDocument;
using Filmify.Models;
using Filmify.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Filmify.Controllers
{
    public class MediosController : Controller
    {
        private readonly IRepositorioMedios repositorioMedios;
        private readonly IRepositorioResenas repositorioResenas;
        private readonly IRepositorioComentarios repositorioComentarios;

        public MediosController(IRepositorioMedios repositorioMedios, IRepositorioResenas repositorioResenas, IRepositorioComentarios repositorioComentarios)
        {
            this.repositorioMedios = repositorioMedios;
            this.repositorioResenas = repositorioResenas;
            this.repositorioComentarios = repositorioComentarios;
        }

        public async Task<IActionResult> Index()
        {
            var peliculas = await repositorioMedios.ObtenerPeliculas();
            var series = await repositorioMedios.ObtenerSeries();


            var modelo = new MediosIndexViewModel
            {
                Peliculas = peliculas.Take(4).ToList(),
                Series = series.Take(4).ToList()
            };

            return View(modelo);

        }

        [HttpGet]
        [Route("Medios/Detalles/{medioId}")]
        public async Task<IActionResult> Detalles(int medioId)
        {
            var medioDb = await repositorioMedios.ObtenerPorId(medioId);

            if (medioDb == null)
            {
                return NotFound();
            }

            var nombresGeneros = await repositorioMedios.ObtenerNombresGenerosPorMedio(medioId);
            var resenasDb = await repositorioResenas.ObtenerResenasPorMedioId(medioId);

            var Resenas = resenasDb.Select(r => new ResenaViewModel
            {
                ResenaId = r.ResenaId,
                UsuarioId = r.UsuarioId,
                MedioId = r.MedioId,
                Nombre = r.Nombre, 
                Texto = r.Texto,
                Calificacion = r.Calificacion,
                FechaCreacion = r.FechaCreacion,
                PerfilURL = r.PerfilURL,
            }).ToList();


            foreach (var resenaVm in Resenas)
            {
                var comentarios = await repositorioComentarios.ObtenerPorResenaId(resenaVm.ResenaId);
                resenaVm.Comentarios = comentarios.ToList();
                
            }

            var resena = await repositorioResenas.ObtenerCalificacionPromedio(medioId);

            var viewModel = new MedioViewModel
            {
                MedioId = medioDb.MedioId,
                Titulo = medioDb.Titulo,
                PosterUrl = medioDb.PosterUrl,
                Sinopsis = medioDb.Sinopsis,
                AnioLanzamiento = medioDb.FechaEstreno.Year,
                CalificacionPromedio = resena.Calificacion,

                Generos = nombresGeneros.ToList(),
                Resenas = Resenas.ToList(),
            };

            return View(viewModel);
        }
        public async Task<IActionResult> Peliculas()
        {
            var peliculas = await repositorioMedios.ObtenerPeliculas();
            var modelo = new MediosIndexViewModel
            {
                Peliculas = peliculas
            };
           
            return View("Index", modelo);
        }

        public async Task<IActionResult> Series()
        {
            var series = await repositorioMedios.ObtenerSeries();
            var modelo = new MediosIndexViewModel
            {
                Series = series
            };
           
            return View("Index", modelo);
        }
    }
}
