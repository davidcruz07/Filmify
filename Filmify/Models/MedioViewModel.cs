// Models/MedioViewModel.cs (o PeliculaSerieDetallesViewModel.cs)
using System.Collections.Generic;

namespace Filmify.Models
{

    public class MedioViewModel
    {
        public int MedioId { get; set; }
        public string Titulo { get; set; }
        public string PosterUrl { get; set; } 
        public string Sinopsis { get; set; }
        
        public List<string> Generos { get; set; } = new List<string>();
        
        public int AnioLanzamiento { get; set; }
        public decimal CalificacionPromedio { get; set; }

        public List<ResenaViewModel> Resenas { get; set; } = new List<ResenaViewModel>();
    }

    public class ResenaViewModel // Un ViewModel para cada reseña
    {
        public int ResenaId { get; set; }
        public int MedioId { get; set; }
        public string Nombre { get; set; }

        public string TituloMedio { get; set; }
        public string Texto { get; set; }
        public int Calificacion { get; set; } // Por ejemplo, de 1 a 5 estrellas
        public DateTime FechaCreacion { get; set; }

        public int UsuarioId { get; set; }
        public string PerfilURL { get; set; }
        public IEnumerable<Comentario> Comentarios { get; set; }
    }
}