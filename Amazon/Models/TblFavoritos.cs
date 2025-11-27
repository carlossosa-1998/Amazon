using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblFavoritos
    {
        public int id_usuario { get; set; } // PK Compuesta
        public int id_producto { get; set; } // PK Compuesta
        public DateTime? fecha_agregado { get; set; }
    }
}