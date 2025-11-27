using Dapper;
using Microsoft.Data.SqlClient;
using Amazon.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Amazon.Repositories
{
    public interface ITblClientesRepository
    {
        Task<TblUsuarios> ValidarLogin(string correo, string contrasenia);
        Task<int> RegistrarUsuario(TblUsuarios usuario);
        Task<TblUsuarios> ObtenerPerfil(int idUsuario);
        Task<IEnumerable<TblDirecciones>> ObtenerDirecciones(int idUsuario);
        Task<int> AgregarDireccion(TblDirecciones direccion);
    }

    public class TblClientesRepository : ITblClientesRepository
    {
        private readonly string cadena;

        public TblClientesRepository(IConfiguration config)
        {
            cadena = config.GetConnectionString("Default");
        }

        public async Task<TblUsuarios> ValidarLogin(string correo, string contrasenia)
        {
            using var con = new SqlConnection(cadena);
            string sql = "SELECT * FROM tbl_usuarios WHERE correo_electronico = @Correo AND contrasenia = @Pass";
            return await con.QueryFirstOrDefaultAsync<TblUsuarios>(sql, new { Correo = correo, Pass = contrasenia });
        }

        public async Task<int> RegistrarUsuario(TblUsuarios usuario)
        {
            using var con = new SqlConnection(cadena);

            string sql = @"
                DECLARE @NextId INT;
                SELECT @NextId = ISNULL(MAX(id_usuario), 0) + 1 FROM tbl_usuarios WITH (UPDLOCK, HOLDLOCK);

                INSERT INTO tbl_usuarios (id_usuario, correo_electronico, contrasenia, nombre, apellido, fecha_registro, estado_cuenta)
                VALUES (@NextId, @correo_electronico, @contrasenia, @nombre, @apellido, GETDATE(), 'A');
                
                INSERT INTO tbl_clientes (id_cliente, nivel_fidelidad, saldo_puntos) 
                VALUES (@NextId, 'BRONCE', 0);

                SELECT @NextId;
            ";

            int idUsuario = await con.QuerySingleAsync<int>(sql, usuario);

            return idUsuario;
        }

        public async Task<TblUsuarios> ObtenerPerfil(int idUsuario)
        {
            using var con = new SqlConnection(cadena);
            return await con.QueryFirstOrDefaultAsync<TblUsuarios>("SELECT * FROM tbl_usuarios WHERE id_usuario = @Id", new { Id = idUsuario });
        }

        public async Task<IEnumerable<TblDirecciones>> ObtenerDirecciones(int idUsuario)
        {
            using var con = new SqlConnection(cadena);
            return await con.QueryAsync<TblDirecciones>("SELECT * FROM tbl_direcciones WHERE id_usuario = @Id", new { Id = idUsuario });
        }

        public async Task<int> AgregarDireccion(TblDirecciones direccion)
        {
            using var con = new SqlConnection(cadena);
            string sql = @"
                INSERT INTO tbl_direcciones (id_usuario, linea_direccion1, codigo_postal, es_principal)
                VALUES (@id_usuario, @linea_direccion1, @codigo_postal, 'N');
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int newId = await con.QuerySingleAsync<int>(sql, direccion);
            return newId;
        }
    }
}