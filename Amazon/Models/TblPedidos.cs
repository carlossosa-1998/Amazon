using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblPedidos
    {
        public int id_pedido { get; set; }
        public int id_cliente { get; set; }
        public DateTime? fecha_pedido { get; set; }
        public string estado_pedido { get; set; }
        public int id_direccion { get; set; }
        public decimal subtotal { get; set; }
        public decimal? costo_envio { get; set; }
        public decimal? total_impuestos { get; set; }
        public decimal total_final { get; set; }
        public int id_cupon_aplicado { get; set; }
    }
}