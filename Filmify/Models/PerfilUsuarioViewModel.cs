using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Filmify.Models
{
    public class PerfilUsuarioViewModel
    {
        public int UsuarioId { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Bio { get; set; }
        public int? PeliculaMedioId { get; set; }
        public int? SerieMedioId { get; set; }

        public string PerfilURL { get; set; }
        public string PortadaURL { get; set; }

        public IEnumerable<ResenaViewModel> Resenas { get; set; }
        public IEnumerable<SelectListItem> PeliculasFavoritas { get; set; }
        public IEnumerable<SelectListItem> SeriesFavoritas { get; set; }
    }
}
