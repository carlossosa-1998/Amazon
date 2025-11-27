using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblAlmacenes
    {
        public int id_almacen { get; set; }
        public int id_direccion { get; set; }
        public string nombre { get; set; }
        public string direccion_completa { get; set; }
    }
}