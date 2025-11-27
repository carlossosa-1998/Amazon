using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblUbicaciones
    {
        public int id_ubicacion { get; set; }
        public int id_tipo_ubicacion { get; set; }
        public string nombre { get; set; }
        public int? id_ubicacion_padre { get; set; }
    }
}