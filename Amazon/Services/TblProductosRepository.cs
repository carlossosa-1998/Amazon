using Dapper;
using Microsoft.Data.SqlClient;
using Amazon.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Amazon.Repositories
{
    public interface ITblProductosRepository
    {
        Task<IEnumerable<ProductoListado>> ObtenerListaProductos(string busqueda = null);
        Task<ProductoListado> ObtenerDetallesProducto(int idProducto);
        Task EliminarProducto(int idProducto);
    }

    public class TblProductosRepository : ITblProductosRepository
    {
        private readonly string cadena;

        public TblProductosRepository(IConfiguration config)
        {
            cadena = config.GetConnectionString("Default");
        }

        public async Task<IEnumerable<ProductoListado>> ObtenerListaProductos(string busqueda = null)
        {
            using var con = new SqlConnection(cadena);
            string sql = @"
                SELECT 
                    p.id_producto, 
                    p.nombre, 
                    MAX(CAST(p.descripcion AS NVARCHAR(MAX))) as descripcion, 
                    MAX(CAST(i.url_imagen AS NVARCHAR(MAX))) as url_imagen_principal, 
                    MIN(v.precio) as precio_minimo
                FROM tbl_productos p
                JOIN tbl_variantes_productos v ON p.id_producto = v.id_producto
                LEFT JOIN tbl_imagenes_productos i ON p.id_producto = i.id_producto AND i.es_pricipal = 'Y'
                WHERE @Busqueda IS NULL OR p.nombre LIKE '%' + @Busqueda + '%'
                GROUP BY p.id_producto, p.nombre";

            return await con.QueryAsync<ProductoListado>(sql, new { Busqueda = busqueda });
        }

        public async Task<ProductoListado> ObtenerDetallesProducto(int idProducto)
        {
            using var con = new SqlConnection(cadena);
            string sql = @"
                SELECT 
                    p.id_producto, 
                    p.nombre, 
                    MAX(CAST(p.descripcion AS NVARCHAR(MAX))) as descripcion, 
                    MAX(CAST(i.url_imagen AS NVARCHAR(MAX))) as url_imagen_principal, 
                    MIN(v.precio) as precio_minimo
                FROM tbl_productos p
                JOIN tbl_variantes_productos v ON p.id_producto = v.id_producto
                LEFT JOIN tbl_imagenes_productos i ON p.id_producto = i.id_producto AND i.es_pricipal = 'Y'
                WHERE p.id_producto = @IdProducto
                GROUP BY p.id_producto, p.nombre";

            return await con.QueryFirstOrDefaultAsync<ProductoListado>(sql, new { IdProducto = idProducto });
        }

        public async Task EliminarProducto(int idProducto)
        {
            using var con = new SqlConnection(cadena);
            string sql = "DELETE FROM tbl_productos WHERE id_producto = @IdProducto";
            await con.ExecuteAsync(sql, new { IdProducto = idProducto });
        }
    }
}