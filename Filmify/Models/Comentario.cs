using System.ComponentModel.DataAnnotations;

namespace Filmify.Models
{
    public class Comentario
    {
        public int ComentarioId { get; set; }
        public int ResenaId { get; set; }
        public int UsuarioId { get; set; }

        [Required]
        public string TextoComentario { get; set; }
        public DateTime FechaCreacion { get; set; }

        public string Nombre { get; set; }
        public string PerfilURL { get; set; }
    }
}
