using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblResenias
    {
        public int id_resenia { get; set; }
        public int id_producto { get; set; }
        public int id_cliente { get; set; }
        public decimal calificacion { get; set; }
        public string titulo { get; set; }
        public string comentario { get; set; } // TEXT
        public DateTime? fecha_resenia { get; set; }
        public string compra_verificada { get; set; } // CHAR(1)
    }
}