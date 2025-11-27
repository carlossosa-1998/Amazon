using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblCarritoDetalle
    {
        public int id_carrito { get; set; } // PK Compuesta
        public int id_variante { get; set; } // PK Compuesta
        public short cantidad { get; set; } // SMALLINT
        public DateTime? fecha_agregado { get; set; }
    }
}