using System.ComponentModel.DataAnnotations;

namespace Filmify.Models
{
    public class BusquedaViewModel
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Busqueda { get; set; }
        public IEnumerable<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public IEnumerable<Medio> Medios { get; set; } = new List<Medio>();
    }
}
