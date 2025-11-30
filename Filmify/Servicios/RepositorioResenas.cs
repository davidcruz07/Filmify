using Dapper;
using Filmify.Models;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using static Filmify.Models.FavoritosViewModel;

namespace Filmify.Servicios
{
    public interface IRepositorioResenas
    {
        Task Actualizar(int usuarioId, int resenaId, int calificacion, string texto);
        Task Borrar(int usuarioId, int resenaId);
        Task Crear(CrearResenaViewModel resena);
        Task<Resena> ObtenerResenasPorUsuarioyResenaId(int usuarioId, int resenaId);
        Task<IEnumerable<Resena>> ObtenerResenasPorMedioId(int medioId);
        Task<Resena> ObtenerResenasPorId(int resenaId);
        Task<IEnumerable<Resena>> ObtenerResenasPorUsuarioId(int usuarioId);
        Task<Resena> ObtenerCalificacionPromedio(int medioId);
    }
    public class RepositorioResenas : IRepositorioResenas
    {


        private readonly string connectionString;

        public RepositorioResenas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Crear(CrearResenaViewModel resena)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>
                ("InsertarResena",
                new
                {
                    calificacion = resena.Calificacion,
                    texto = resena.Texto,
                    usuarioId = resena.UsuarioId,
                    medioId = resena.MedioId

                },
                commandType: System.Data.CommandType.StoredProcedure);

            resena.ResenaId = id;
        }

        public async Task<IEnumerable<Resena>> ObtenerResenasPorMedioId(int medioId)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
                SELECT 
                    R.ResenaId, R.Texto, R.Calificacion, R.FechaCreacion, R.UsuarioId, 
                    U.Nombre AS Nombre, U.PerfilURL AS PerfilURL
                FROM Resenas R
                INNER JOIN Usuarios U ON R.UsuarioId = U.UsuarioId
                WHERE R.MedioId = @MedioId
                ORDER BY R.FechaCreacion DESC;
            ";

            return await connection.QueryAsync<Resena>(sql, new { MedioId = medioId });
        }

        public async Task<Resena> ObtenerCalificacionPromedio(int medioId)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
                SELECT 
                    AVG(Calificacion) AS Calificacion
                FROM Resenas
                WHERE MedioId = @MedioId
            ";

            return await connection.QueryFirstOrDefaultAsync<Resena>(sql, new { MedioId = medioId });
        }

        public async Task Borrar(int usuarioId, int resenaId)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("DELETE Resenas WHERE UsuarioId = @UsuarioId AND ResenaId = @ResenaId",
                                            new { UsuarioId = usuarioId, ResenaId = resenaId });
        }

        public async Task<Resena> ObtenerResenasPorId(int resenaId)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
                SELECT 
                    ResenaId, Texto, Calificacion, FechaCreacion, UsuarioId, MedioId 
                FROM Resenas
                WHERE ResenaId = @ResenaId
            ";

            return await connection.QueryFirstOrDefaultAsync<Resena>(sql, new { ResenaId = resenaId });
        }


        public async Task<Resena> ObtenerResenasPorUsuarioyResenaId(int usuarioId, int resenaId)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
                SELECT 
                    ResenaId, Texto, Calificacion, FechaCreacion, UsuarioId, MedioId 
                FROM Resenas
                WHERE UsuarioId = @UsuarioId AND ResenaId = @ResenaId
            ";

            return await connection.QueryFirstOrDefaultAsync<Resena>(sql, new { UsuarioId = usuarioId, ResenaId = resenaId });
        }

        public async Task Actualizar(int usuarioId, int resenaId, int calificacion, string texto)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE Resenas SET Calificacion = @Calificacion, Texto = @Texto
                                            WHERE UsuarioId = @UsuarioId AND ResenaId = @ResenaId",
                                            new { UsuarioId = usuarioId, ResenaId = resenaId, Calificacion = calificacion, Texto = texto});
        }



        public async Task<IEnumerable<Resena>> ObtenerResenasPorUsuarioId(int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);

            var sql = @"
                SELECT 
                    R.ResenaId, R.Texto, R.Calificacion, R.FechaCreacion, R.UsuarioId as UsuarioId, 
                    M.Titulo AS TituloMedio, R.MedioId as MedioId
                FROM Resenas R
                INNER JOIN Medios M ON R.MedioId = M.MedioId
                WHERE R.UsuarioId = @UsuarioId
                ORDER BY R.FechaCreacion DESC;
            ";

            return await connection.QueryAsync<Resena>(sql, new { UsuarioId = usuarioId });
        }
    }


}