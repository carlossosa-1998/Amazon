using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblVariantesProductos
    {
        public int id_variante { get; set; }
        public int id_producto { get; set; }
        public string sku { get; set; }
        public decimal precio { get; set; }
        public string imagen_especifica_url { get; set; }
        public decimal? peso_kg { get; set; }
        public string dimensiones { get; set; }
    }
}