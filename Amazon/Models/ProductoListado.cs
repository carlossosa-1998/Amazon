using System;

namespace Amazon.Models
{
    public class ProductoListado
    {
        public int id_producto { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public decimal precio_minimo { get; set; }
        public string url_imagen_principal { get; set; }
    }
}