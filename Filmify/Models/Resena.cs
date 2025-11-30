using System.ComponentModel.DataAnnotations;

namespace Filmify.Models
{
    public class Resena
    {
        public int ResenaId { get; set; }

        [Range(1, 5, ErrorMessage = "La calificacion debe estar entre 1 y 5")]
        public int Calificacion { get; set; }

        [Required(ErrorMessage = "El texto de la reseña es obligatorio")]
        public string Texto { get; set; }

        public DateTime FechaCreacion { get; set; } 

        public int UsuarioId { get; set; }

        public string Nombre {  get; set; }
        public string PerfilURL { get; set; }

        public int MedioId { get; set; }
        public string TituloMedio { get; set; }
    }
}
