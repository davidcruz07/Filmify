using Dapper;
using Filmify.Models;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using static Filmify.Models.FavoritosViewModel;

namespace Filmify.Servicios
{
    public interface IRepositorioFavoritos
    {
        Task Borrar(int usuarioId, int medioId);
        Task Crear(Favorito favorito);
        Task<bool> Existe(int medioId, int usuarioId);
        Task<IEnumerable<Favorito>> Obtener(int usuarioId);
        Task<IEnumerable<FavoritoViewModel>> ObtenerPelisFavs(int usuarioId);
        Task<Favorito> ObtenerPorMedioId(int usuarioId, int medioId);
        Task<IEnumerable<FavoritoViewModel>> ObtenerSeriesFavs(int usuarioId);
        Task Ordenar(IEnumerable<Favorito> FavoritosOrdenados);
    }
    public class RepositorioFavoritos : IRepositorioFavoritos
    {
        private readonly string connectionString;

        public RepositorioFavoritos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public async Task Crear(Favorito favorito)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>
                ("GuardarFavorito",
                new
                {
                    usuarioId = favorito.UsuarioId,
                    medioId = favorito.MedioId

                },
                commandType: System.Data.CommandType.StoredProcedure);

            favorito.FavoritoId = id;
        }

        public async Task<IEnumerable<FavoritoViewModel>> ObtenerPelisFavs(int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<FavoritoViewModel>(
                @"SELECT Medios.MedioId, Medios.Titulo, Medios.PosterUrl, Favoritos.Orden FROM Favoritos
                  INNER JOIN Medios ON Favoritos.MedioId = Medios.MedioId
                  WHERE Favoritos.UsuarioId = @UsuarioId AND Medios.TipoId = 1
                  ORDER BY Favoritos.Orden",
                  new { usuarioId });
        }

        public async Task<IEnumerable<FavoritoViewModel>> ObtenerSeriesFavs(int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<FavoritoViewModel>(
                @"SELECT Medios.MedioId, Medios.Titulo, Medios.PosterUrl, Favoritos.Orden FROM Favoritos
                  INNER JOIN Medios ON Favoritos.MedioId = Medios.MedioId
                  WHERE Favoritos.UsuarioId = @UsuarioId AND Medios.TipoId = 2
                  ORDER BY Favoritos.Orden",
                new { usuarioId });
        }

        public async Task<bool> Existe(int medioId, int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>(
                @"SELECT 1 FROM Favoritos
                    WHERE MedioId = @MedioId AND UsuarioId = @UsuarioId",
                    new { medioId, usuarioId });
            return existe == 1;
        }

        public async Task Borrar(int usuarioId, int medioId)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("DELETE Favoritos WHERE UsuarioId = @UsuarioId AND MedioId = @MedioId",
                                            new { UsuarioId = usuarioId, MedioId = medioId });
        }

        public async Task Ordenar(IEnumerable<Favorito> FavoritosOrdenados)
        {
            var query = "UPDATE Favoritos SET Orden = @Orden WHERE UsuarioId = @UsuarioId AND MedioId = @MedioId";
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(query, FavoritosOrdenados);
        }

        public async Task<IEnumerable<Favorito>> Obtener(int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Favorito>(
                $@"SELECT MedioId, UsuarioId, Orden FROM Favoritos
                   WHERE UsuarioId = @UsuarioId
                   ORDER By Orden", new { usuarioId });

        }

        public async Task<Favorito> ObtenerPorMedioId(int usuarioId, int medioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Favorito>(
                @"SELECT FavoritoId, UsuarioId, Orden FROM Favoritos
                   WHERE UsuarioId = @UsuarioId AND MedioId = @MedioId
                   ", new {UsuarioId = usuarioId, MedioId = medioId });

        }




    }
}
