using System.ComponentModel.DataAnnotations;

namespace Filmify.Models
{
    public class CrearResenaViewModel
    {
        public int ResenaId { get; set; }
        public int MedioId { get; set; }
        public string Nombre { get; set; }
        public int UsuarioId { get; set; }
        public string TituloMedio { get; set; }
        public string PosterUrl { get; set; }
        public int AnioLanzamiento { get; set; }
        public string Sinopsis { get; set; }

        [Required]
        public int Calificacion { get; set; }
        [Required]
        public string Texto { get; set; }
    }
}