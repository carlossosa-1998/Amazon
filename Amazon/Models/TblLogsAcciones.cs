using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblLogsAcciones
    {
        public int id_log { get; set; }
        public int id_usuario { get; set; }
        public string accion { get; set; }
        public string detalle { get; set; } // TEXT
        public DateTime? fecha_accion { get; set; }
        public string ip_origen { get; set; }
    }
}