using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblRoles
    {
        public int id_rol { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
    }
}