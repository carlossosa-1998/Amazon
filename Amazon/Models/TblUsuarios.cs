using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblUsuarios
    {
        public int id_usuario { get; set; }
        public string no_identificacion { get; set; }
        public string correo_electronico { get; set; }
        public string contrasenia { get; set; } // ¡Cuidado! Nunca retornar contraseñas en queries
        public string nombre { get; set; }
        public string apellido { get; set; }
        public string telefono { get; set; }
        public DateTime? fecha_registro { get; set; }
        public DateTime? fecha_nacimiento { get; set; }
        public string estado_cuenta { get; set; } // CHAR(1)
        public string foto_perfil_url { get; set; }
    }
}