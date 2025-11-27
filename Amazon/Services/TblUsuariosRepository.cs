using Amazon.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace Amazon.Repositories
{
    public interface ITblUsuariosRepository
    {
        Task<IEnumerable<TblUsuarios>> ObtenerUsuarios();
        Task<TblUsuarios> ObtenerUsuario(int id);
        Task<int> AgregarUsuario(TblUsuarios usuario);
        Task<int> ActualizarUsuario(TblUsuarios usuario);
        Task<int> EliminarUsuario(int id);
    }

    public class TblUsuariosRepository : ITblUsuariosRepository
    {
        private readonly string cadena;

        public TblUsuariosRepository(IConfiguration config)
        {
            cadena = config.GetConnectionString("Default");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(cadena);
        }

        public async Task<IEnumerable<TblUsuarios>> ObtenerUsuarios()
        {
            using var con = CreateConnection();
            var sql = "SELECT id_usuario, correo_electronico, nombre, apellido FROM tbl_usuarios";
            var resultado = await con.QueryAsync<TblUsuarios>(sql);
            return resultado.AsList();
        }

        public async Task<TblUsuarios> ObtenerUsuario(int id)
        {
            using var con = CreateConnection();
            string sql = "SELECT * FROM tbl_usuarios WHERE id_usuario = @IdUsuario";
            return await con.QueryFirstOrDefaultAsync<TblUsuarios>(sql, new { IdUsuario = id });
        }

        public async Task<int> AgregarUsuario(TblUsuarios usuario)
        {
            using var con = CreateConnection();
            string sql = @"
                INSERT INTO tbl_usuarios (correo_electronico, contrasenia, nombre, apellido, fecha_registro, estado_cuenta) 
                VALUES (@CorreoElectronico, @Contrasenia, @Nombre, @Apellido, GETDATE(), 'A');
                
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await con.QueryFirstOrDefaultAsync<int>(sql, usuario);
        }

        public async Task<int> ActualizarUsuario(TblUsuarios usuario)
        {
            using var con = CreateConnection();
            string sql = @"
                UPDATE tbl_usuarios SET 
                    correo_electronico = @CorreoElectronico, 
                    nombre = @Nombre, 
                    apellido = @Apellido, 
                    telefono = @Telefono
                WHERE id_usuario = @id_usuario";

            return await con.ExecuteAsync(sql, usuario);
        }

        public async Task<int> EliminarUsuario(int id)
        {
            using var con = CreateConnection();
            string sql = "DELETE FROM tbl_usuarios WHERE id_usuario = @IdUsuario";
            return await con.ExecuteAsync(sql, new { IdUsuario = id });
        }
    }
}