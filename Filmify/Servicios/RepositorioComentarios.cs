using Dapper;
using Filmify.Models;
using Microsoft.Data.SqlClient;

namespace Filmify.Servicios
{
    public interface IRepositorioComentarios
    {
        Task Actualizar(int comentarioId, string TextoComentario);
        Task Borrar(int comentarioId);
        Task Crear(Comentario comentario);
        Task<Comentario> ObtenerPorId(int comentarioId);
        Task<IEnumerable<Comentario>> ObtenerPorResenaId(int resenaId);
    }
    public class RepositorioComentarios : IRepositorioComentarios
    {
        private readonly string connectionString;

        public RepositorioComentarios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Crear(Comentario comentario)
        {
            using var connection = new SqlConnection(connectionString);

            var id = await connection.QuerySingleAsync<int>(
                @"INSERT INTO Comentarios (ResenaId, UsuarioId, TextoComentario)
                VALUES (@ResenaId, @UsuarioId, @TextoComentario);
          
                SELECT SCOPE_IDENTITY();",
                comentario
            );

            comentario.ComentarioId = id;
        }


        public async Task<IEnumerable<Comentario>> ObtenerPorResenaId(int resenaId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Comentario>(
                @"SELECT 
                    c.[ComentarioId], 
                    c.[ResenaId], 
                    c.[UsuarioId], 
                    c.[TextoComentario], 
                    c.[FechaCreacion],
                    u.[Nombre],
                    u.[PerfilURL]
                  FROM [Comentarios] c
                  INNER JOIN [Usuarios] u ON u.[UsuarioId] = c.[UsuarioId]
                  WHERE c.[ResenaId] = @ResenaId
                  ORDER BY c.[FechaCreacion] DESC",
                new { ResenaId = resenaId }
            );
        }

        public async Task<Comentario> ObtenerPorId(int comentarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Comentario>(
                @"SELECT ComentarioId, TextoComentario, UsuarioId, ResenaId, FechaCreacion 
                  FROM Comentarios
                  WHERE ComentarioId = @ComentarioId", new { ComentarioId = comentarioId });
        }

        public async Task Actualizar(int comentarioId, string TextoComentario)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.ExecuteAsync(@"UPDATE Comentarios SET TextoComentario = @TextoComentario,
                                        FechaCreacion = GETDATE()
                                      WHERE ComentarioId = @ComentarioId", new { TextoComentario, ComentarioId = comentarioId });

        }

        public async Task Borrar(int comentarioId)
        {
            using var connection = new SqlConnection(connectionString);

            await connection.ExecuteAsync(
               @"DELETE FROM Comentarios 
                WHERE ComentarioId = @ComentarioId",
                new { ComentarioId = comentarioId }
            );
        }

    }
}
