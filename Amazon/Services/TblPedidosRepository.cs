using Dapper;
using Microsoft.Data.SqlClient;
using Amazon.Models;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Amazon.Repositories
{
    public interface ITblPedidosRepository
    {
        Task<int> ObtenerOCrearCarrito(int idCliente);
        Task AgregarItemACarrito(int idCarrito, int idVariante, int cantidad);
        Task<IEnumerable<dynamic>> ObtenerDetallesCarrito(int idCarrito);
        Task<int> CrearPedidoDesdeCarrito(int idCliente, int idDireccion, int idCarrito);
        Task<IEnumerable<TblPedidos>> ObtenerHistorialPedidos(int idCliente);
        Task<TblPedidos> ObtenerPedido(int idPedido);
        Task<IEnumerable<TblDetallesPedidos>> ObtenerDetallesDePedido(int idPedido);
        Task VaciarCarrito(int idCarrito);
        Task<IEnumerable<TblPedidos>> ObtenerTodosLosPedidos();
    }

    public class TblPedidosRepository : ITblPedidosRepository
    {
        private readonly string cadena;

        public TblPedidosRepository(IConfiguration config)
        {
            // Usamos la cadena de conexión "Default" según la indicación del usuario.
            cadena = config.GetConnectionString("Default");
        }

        public async Task<int> ObtenerOCrearCarrito(int idCliente)
        {
            using var con = new SqlConnection(cadena);
            string sqlBusqueda = "SELECT id_carrito FROM tbl_carritos WHERE id_cliente = @IdCliente";
            int idCarrito = await con.QueryFirstOrDefaultAsync<int>(sqlBusqueda, new { IdCliente = idCliente });

            if (idCarrito == 0)
            {
                // **CORRECCIÓN:** id_carrito no es IDENTITY. Simulamos el auto-incremento.
                string sqlCrear = @"
                    DECLARE @NewCarritoId INT = (SELECT ISNULL(MAX(id_carrito), 0) FROM tbl_carritos) + 1;

                    INSERT INTO tbl_carritos (id_carrito, id_cliente, fecha_actualizacion) 
                    VALUES (@NewCarritoId, @IdCliente, GETDATE());

                    SELECT @NewCarritoId;";

                // Usamos QuerySingleAsync para obtener el ID calculado.
                idCarrito = await con.QuerySingleAsync<int>(sqlCrear, new { IdCliente = idCliente });
            }
            return idCarrito;
        }

        public async Task AgregarItemACarrito(int idCarrito, int idVariante, int cantidad)
        {
            using var con = new SqlConnection(cadena);
            string sqlCheck = "SELECT COUNT(*) FROM tbl_carrito_detalle WHERE id_carrito = @IdC AND id_variante = @IdV";
            int existe = await con.ExecuteScalarAsync<int>(sqlCheck, new { IdC = idCarrito, IdV = idVariante });

            if (existe > 0)
            {
                string sqlUpdate = "UPDATE tbl_carrito_detalle SET cantidad = cantidad + @Cant, fecha_agregado = GETDATE() WHERE id_carrito = @IdC AND id_variante = @IdV";
                await con.ExecuteAsync(sqlUpdate, new { IdC = idCarrito, IdV = idVariante, Cant = cantidad });
            }
            else
            {
                string sqlInsert = "INSERT INTO tbl_carrito_detalle (id_carrito, id_variante, cantidad, fecha_agregado) VALUES (@IdC, @IdV, @Cant, GETDATE())";
                await con.ExecuteAsync(sqlInsert, new { IdC = idCarrito, IdV = idVariante, Cant = cantidad });
            }
        }

        public async Task<IEnumerable<dynamic>> ObtenerDetallesCarrito(int idCarrito)
        {
            using var con = new SqlConnection(cadena);
            string sql = @"
                SELECT cd.cantidad, p.nombre, v.precio, (v.precio * cd.cantidad) as subtotal
                FROM tbl_carrito_detalle cd
                JOIN tbl_variantes_productos v ON cd.id_variante = v.id_variante
                JOIN tbl_productos p ON v.id_producto = p.id_producto
                WHERE cd.id_carrito = @IdCarrito";
            return await con.QueryAsync(sql, new { IdCarrito = idCarrito });
        }

        public async Task<int> CrearPedidoDesdeCarrito(int idCliente, int idDireccion, int idCarrito)
        {
            using var con = new SqlConnection(cadena);
            await con.OpenAsync();
            using var tran = con.BeginTransaction();

            try
            {
                string sqlTotal = @"
                    SELECT SUM(v.precio * cd.cantidad) 
                    FROM tbl_carrito_detalle cd
                    JOIN tbl_variantes_productos v ON cd.id_variante = v.id_variante
                    WHERE cd.id_carrito = @IdCarrito";
                decimal total = await con.ExecuteScalarAsync<decimal>(sqlTotal, new { IdCarrito = idCarrito }, tran);

                // **CORRECCIÓN 1:** Asumiendo que id_pedido tampoco es IDENTITY, simulamos auto-incremento.
                string sqlPedido = @"
                    DECLARE @NewPedidoId INT = (SELECT ISNULL(MAX(id_pedido), 0) FROM tbl_pedidos) + 1;

                    INSERT INTO tbl_pedidos (id_pedido, id_cliente, fecha_pedido, estado_pedido, id_direccion, subtotal, total_final, id_cupon_aplicado)
                    VALUES (@NewPedidoId, @IdCliente, GETDATE(), 'PENDIENTE', @IdDireccion, @Total, @Total, 1);
                    
                    SELECT @NewPedidoId;";

                // Usamos QuerySingleAsync para obtener el ID calculado.
                int idPedido = await con.QuerySingleAsync<int>(sqlPedido, new { IdCliente = idCliente, IdDireccion = idDireccion, Total = total }, tran);

                // **CORRECCIÓN 2 (Mejorada):** Mueve la lógica de generación del ID máximo de detalle al SQL.
                string sqlDetalle = @"
                    -- Obtenemos el ID máximo actual e iniciamos la secuencia
                    DECLARE @StartId INT = (SELECT ISNULL(MAX(id_detalle), 0) FROM tbl_detalles_pedidos);

                    WITH DetalleCarrito AS (
                        SELECT 
                            cd.id_variante, 
                            cd.cantidad, 
                            v.precio AS precio_unitario, 
                            (v.precio * cd.cantidad) AS subtotal_linea,
                            -- Generamos una secuencia que comienza en 1
                            ROW_NUMBER() OVER (ORDER BY cd.id_variante) AS RowNum
                        FROM tbl_carrito_detalle cd
                        JOIN tbl_variantes_productos v ON cd.id_variante = v.id_variante
                        WHERE cd.id_carrito = @IdCarrito
                    )
                    INSERT INTO tbl_detalles_pedidos (id_detalle, id_pedido, id_variante, cantidad, precio_unitario, subtotal_linea)
                    SELECT 
                        @StartId + dc.RowNum, -- Calcula el nuevo ID único para cada fila
                        @IdPedido, 
                        dc.id_variante, 
                        dc.cantidad, 
                        dc.precio_unitario, 
                        dc.subtotal_linea
                    FROM DetalleCarrito dc";

                // Los parámetros son ahora solo los IDs necesarios
                await con.ExecuteAsync(sqlDetalle, new { IdPedido = idPedido, IdCarrito = idCarrito }, tran);

                string sqlVaciar = "DELETE FROM tbl_carrito_detalle WHERE id_carrito = @IdCarrito";
                await con.ExecuteAsync(sqlVaciar, new { IdCarrito = idCarrito }, tran);

                tran.Commit();
                return idPedido;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<TblPedidos>> ObtenerHistorialPedidos(int idCliente)
        {
            using var con = new SqlConnection(cadena);
            string sql = "SELECT * FROM tbl_pedidos WHERE id_cliente = @IdCliente ORDER BY fecha_pedido DESC";
            return await con.QueryAsync<TblPedidos>(sql, new { IdCliente = idCliente });
        }

        public async Task<TblPedidos> ObtenerPedido(int idPedido)
        {
            using var con = new SqlConnection(cadena);
            string sql = "SELECT * FROM tbl_pedidos WHERE id_pedido = @IdPedido";
            return await con.QueryFirstOrDefaultAsync<TblPedidos>(sql, new { IdPedido = idPedido });
        }

        public async Task<IEnumerable<TblDetallesPedidos>> ObtenerDetallesDePedido(int idPedido)
        {
            using var con = new SqlConnection(cadena);
            string sql = "SELECT * FROM tbl_detalles_pedidos WHERE id_pedido = @IdPedido";
            return await con.QueryAsync<TblDetallesPedidos>(sql, new { IdPedido = idPedido });
        }

        public async Task VaciarCarrito(int idCarrito)
        {
            using var con = new SqlConnection(cadena);
            await con.ExecuteAsync("DELETE FROM tbl_carrito_detalle WHERE id_carrito = @IdCarrito", new { IdCarrito = idCarrito });
        }

        public async Task<IEnumerable<TblPedidos>> ObtenerTodosLosPedidos()
        {
            using var con = new SqlConnection(cadena);
            return await con.QueryAsync<TblPedidos>("SELECT * FROM tbl_pedidos ORDER BY fecha_pedido DESC");
        }
    }
}