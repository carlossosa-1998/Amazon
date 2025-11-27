using Dapper;
using Microsoft.Data.SqlClient;
using Amazon.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Amazon.Repositories
{
    public interface ITblAdminRepository
    {
        Task<IEnumerable<dynamic>> ObtenerResumenVentas();
        Task<IEnumerable<TblInventarios>> ObtenerInventarioCompleto();
    }

    public class TblAdminRepository : ITblAdminRepository
    {
        private readonly string cadena;

        public TblAdminRepository(IConfiguration config)
        {
            cadena = config.GetConnectionString("Default");
        }

        public async Task<IEnumerable<dynamic>> ObtenerResumenVentas()
        {
            using var con = new SqlConnection(cadena);
            string sql = @"
                SELECT 
                    COUNT(id_pedido) as total_pedidos, 
                    SUM(total_final) as ingresos_totales 
                FROM tbl_pedidos";
            return await con.QueryAsync(sql);
        }

        public async Task<IEnumerable<TblInventarios>> ObtenerInventarioCompleto()
        {
            using var con = new SqlConnection(cadena);
            return await con.QueryAsync<TblInventarios>("SELECT * FROM tbl_inventarios");
        }
    }
}