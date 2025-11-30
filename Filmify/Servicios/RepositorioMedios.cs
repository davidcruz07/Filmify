using Dapper;
using Filmify.Models;
using Microsoft.Data.SqlClient;

namespace Filmify.Servicios
{
    public interface IRepositorioMedios
    {
        Task<IEnumerable<Medio>> ObtenerMedios(string busqueda);
        Task<IEnumerable<string>> ObtenerNombresGenerosPorMedio(int medioId);
        Task<IEnumerable<Medio>> ObtenerPeliculas();
        Task<Medio?> ObtenerPorId(int medioId);
        Task<IEnumerable<Medio>> ObtenerSeries();
    }
    public class RepositorioMedios : IRepositorioMedios
    {
        private readonly string connectionString;

        public RepositorioMedios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Medio>> ObtenerPeliculas()
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Medio>(
                $@"SELECT MedioId, Titulo, Sinopsis, Duracion, PosterUrl, FechaEstreno
                    FROM Medios 
                    INNER JOIN Tipos ON Medios.TipoId = Tipos.TipoId
                    WHERE Tipos.TipoId = 1;
                   ");

        }

        public async Task<Medio> ObtenerPorId(int medioId)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Medio>(
                @"SELECT MedioId, Titulo, Sinopsis, Duracion, PosterUrl, FechaEstreno
                FROM Medios 
                WHERE MedioId = @MedioId;",
                  new { MedioId = medioId });
        }


        public async Task<IEnumerable<string>> ObtenerNombresGenerosPorMedio(int medioId)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<string>(
                @"SELECT g.NombreGenero 
                FROM MediosGeneros mg
                INNER JOIN Generos g ON mg.GeneroId = g.GeneroId
                WHERE mg.MedioId = @MedioId;",
                  new { medioId });
        }

        public async Task<IEnumerable<Medio>> ObtenerSeries()
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Medio>(
                $@"SELECT MedioId, Titulo, Sinopsis, Duracion, PosterUrl, FechaEstreno
                    FROM Medios 
                    INNER JOIN Tipos ON Medios.TipoId = Tipos.TipoId
                    WHERE Tipos.TipoId = 2;
                   ");

        }

        public async Task<IEnumerable<Medio>> ObtenerMedios(string busqueda)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Medio>(
                @"SELECT * FROM Medios 
                WHERE Titulo LIKE '%' + @Busqueda + '%';",
                new { Busqueda = busqueda });
        }


    }
}
