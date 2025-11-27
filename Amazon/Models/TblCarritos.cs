using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblCarritos
    {
        public int id_carrito { get; set; }
        public int id_cliente { get; set; }
        public DateTime? fecha_actualizacion { get; set; }
    }
}