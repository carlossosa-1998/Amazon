using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblEspecificacionesProductos
    {
        public int id_especificacion { get; set; }
        public int id_producto { get; set; }
        public string clave_espec { get; set; }
        public string valor_espec { get; set; }
    }
}