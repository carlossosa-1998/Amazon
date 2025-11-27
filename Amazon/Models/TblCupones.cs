using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblCupones
    {
        public int id_cupon { get; set; }
        public string codigo { get; set; }
        public string tipo_descuento { get; set; } // CHAR(1)
        public decimal valor_descuento { get; set; }
        public DateTime fecha_inicio { get; set; }
        public DateTime fecha_expiracion { get; set; }
        public string activo { get; set; } // CHAR(1)
    }
}