using System.ComponentModel.DataAnnotations;

namespace Filmify.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DataType(DataType.Password)]
        public string PasswordHash { get; set; }
        public string Bio { get; set; }

        public string PerfilURL { get; set; }
        public string PortadaURL { get; set; }
        public int PeliculaMedioId { get; set; }
        public int SerieMedioId { get; set; }

    }
}