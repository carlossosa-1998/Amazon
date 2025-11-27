using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblProductos
    {
        public int id_producto { get; set; }
        public int id_categoria { get; set; }
        public int id_vendedor { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; } // TEXT (se mapea a string en C#)
        public DateTime? fecha_publicacion { get; set; }
        public string activo { get; set; } // CHAR(1)
    }
}