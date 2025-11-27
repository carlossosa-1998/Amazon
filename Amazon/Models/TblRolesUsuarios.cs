using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblRolesUsuarios
    {
        public int id_usuario { get; set; } // PK Compuesta
        public int id_rol { get; set; } // PK Compuesta
        public DateTime? fecha_asignacion { get; set; }
    }
}