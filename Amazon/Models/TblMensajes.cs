using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblMensajes
    {
        public int id_mensaje { get; set; }
        public int id_remitente { get; set; }
        public int id_destinatario { get; set; }
        public string asunto { get; set; }
        public string contenido { get; set; } // TEXT
        public DateTime? fecha_envio { get; set; }
        public string leido { get; set; } // CHAR(1)
    }
}