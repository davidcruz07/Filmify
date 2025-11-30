namespace Filmify.Models
{
    public class Favorito
    {
        public int FavoritoId {  get; set; }

        public int UsuarioId { get; set; }

        public int MedioId { get; set; }

        public int Orden {  get; set; }

        public DateTime FechaAgregado { get; set; }
    }
}
