using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblTransaccionesPagos
    {
        public int id_pago { get; set; }
        public int id_pedido { get; set; }
        public int id_metodo_pago { get; set; }
        public decimal monto { get; set; }
        public DateTime? fecha_pago { get; set; }
        public string estado_pago { get; set; }
        public string id_transaccion_externa { get; set; }
    }
}