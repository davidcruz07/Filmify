using Filmify.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc;

namespace Filmify.Servicios
{
    public interface IRepositorioUsuarios
    {
        Task ActualizarPeliDestacada(int usuarioId, int? PeliculaMedioId);
        Task ActualizarSerieDestacada(int usuarioId, int? SerieMedioId);
        Task Crear(Usuario usuario, string passwordPlana);
        Task<bool> Existe(string email);
        Task<Usuario> ValidarUsuario(string email, string passwordHash);
        Task<Usuario> ObtenerPorEmail(string email);
        Task<Usuario> ObtenerPorId(int UsuarioId);
        Task Actualizar(int usuarioId, string Nombre, string Bio, string PerfilURL, string PortadaURL);
        Task<IEnumerable<Usuario>> Buscar(string busqueda);
    }
    public class RepositorioUsuarios : IRepositorioUsuarios
    {
        private readonly string connectionString;

        public RepositorioUsuarios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Crear(Usuario usuario, string passwordPlana)
        {
            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordPlana);

            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await connection.ExecuteAsync(@"
                INSERT INTO Usuarios (Nombre, Email, PasswordHash, Bio)
                VALUES (@Nombre, @Email, @PasswordHash, @Bio);", usuario);
        }

        public async Task<bool> Existe(string email)
        {
            using var connection = new SqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>(
                @"SELECT 1 FROM Usuarios
                    WHERE Email = @Email",
                    new { email});
            return existe == 1;
        }

        public async Task<Usuario> ValidarUsuario(string email, string passwordPlana)
        {
            var usuario = await ObtenerPorEmail(email);

            if (usuario == null)
            {
                return null; // Usuario no existe
            }
            bool esValido = BCrypt.Net.BCrypt.Verify(passwordPlana, usuario.PasswordHash);

            return esValido ? usuario : null;
        }

        public async Task<Usuario> ObtenerPorId(int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Usuario>(
                @"SELECT UsuarioId, Nombre, Bio, PerfilURL, PortadaURL, PeliculaMedioId, SerieMedioId  
                    FROM Usuarios
                  WHERE UsuarioId = @UsuarioId",
                new { UsuarioId = usuarioId});   
        }

        public async Task Actualizar(int usuarioId, string Nombre, string Bio, string PerfilURL, string PortadaURL )
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE Usuarios SET Nombre = @Nombre, Bio = @Bio, PerfilURL = @PerfilURL, 
                                                                PortadaURL = @PortadaURL
                                            WHERE UsuarioId = @UsuarioId",
                                            new { usuarioId, Nombre, Bio, PerfilURL, PortadaURL });
        }

        public async Task ActualizarPeliDestacada(int usuarioId, int? PeliculaMedioId)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE Usuarios SET PeliculaMedioId = @PeliculaMedioId
                                            WHERE UsuarioId = @UsuarioId",
                                            new { usuarioId, PeliculaMedioId });
        }
        public async Task ActualizarSerieDestacada(int usuarioId, int? SerieMedioId)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE Usuarios SET SerieMedioId = @SerieMedioId
                                            WHERE UsuarioId = @UsuarioId",
                                            new { usuarioId, SerieMedioId });
        }

        public async Task<Usuario> ObtenerPorEmail(string email)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Usuario>(
                @"SELECT UsuarioId, Nombre, Email, PasswordHash, Bio, PerfilURL 
          FROM Usuarios
          WHERE Email = @Email",
                  new { email });
        }

        public async Task<IEnumerable<Usuario>> Buscar(string busqueda)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Usuario>(
                @"SELECT * FROM Usuarios 
                WHERE Nombre LIKE '%' + @Busqueda + '%'
                OR Email LIKE '%' + @Busqueda + '%'",
            new { Busqueda = busqueda });
        }
    }


}
