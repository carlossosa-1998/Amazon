using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblCategorias
    {
        public int id_categoria { get; set; }
        public int? id_categoria_padre { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
    }
}