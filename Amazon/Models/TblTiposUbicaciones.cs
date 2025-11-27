using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblTiposUbicaciones
    {
        public int id_tipo_ubicacion { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; } // TEXT
    }
}