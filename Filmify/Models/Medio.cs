namespace Filmify.Models
{
    public class Medio
    {
        public int MedioId { get; set; }
        public string Titulo { get; set; }

        public string Sinopsis { get; set; }

        public DateTime FechaEstreno { get; set; }

        public int Duracion {  get; set; }

        public string PosterUrl { get; set; }

        public int TipoId { get; set; }

        public int CalificacionPromedio { get; set; }

        public List<Genero> Generos { get; set; } = new List<Genero>();


    }
}
