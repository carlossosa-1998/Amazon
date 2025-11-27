using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblDetallesPedidos
    {
        public int id_detalle { get; set; }
        public int id_pedido { get; set; }
        public int id_variante { get; set; }
        public short cantidad { get; set; } // SMALLINT
        public decimal precio_unitario { get; set; }
        public decimal subtotal_linea { get; set; }
    }
}