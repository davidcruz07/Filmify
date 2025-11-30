using Microsoft.AspNetCore.Mvc.Rendering;

namespace Filmify.Models
{
    public class FavoritosViewModel : Medio
    {
        public class FavoritoViewModel
        {
            public int MedioId { get; set; }
            public string Titulo { get; set; }
            public string PosterUrl { get; set; }
            public int Orden { get; set; }
        }

        public class FavoritosIndexViewModel
        {
            public IEnumerable<FavoritoViewModel> PeliculasFavoritas { get; set; }
            public IEnumerable<FavoritoViewModel> SeriesFavoritas { get; set; }
        }


    }
}
