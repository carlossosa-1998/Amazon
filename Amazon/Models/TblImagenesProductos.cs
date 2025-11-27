using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblImagenesProductos
    {
        public int id_imagen { get; set; }
        public int id_producto { get; set; }
        public string url_imagen { get; set; }
        public string es_pricipal { get; set; } // CHAR(1)
        public short? orden { get; set; } // SMALLINT
    }
}