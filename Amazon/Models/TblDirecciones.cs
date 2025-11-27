using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblDirecciones
    {
        public int id_direccion { get; set; }
        public int id_ubicacion { get; set; }
        public int id_usuario { get; set; }
        public string linea_direccion1 { get; set; }
        public string linea_direccion2 { get; set; }
        public string codigo_postal { get; set; }
        public string es_principal { get; set; } // CHAR(1)
        public string tipo_direccion { get; set; } // CHAR(1)
    }
}