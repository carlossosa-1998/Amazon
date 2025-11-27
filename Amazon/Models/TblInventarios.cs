using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblInventarios
    {
        public int id_inventario { get; set; }
        public int id_almacen { get; set; }
        public int id_variante { get; set; }
        public int? cantidad_disponible { get; set; }
        public int? cantidad_reserva { get; set; }
        public string ubicacion_pasillo { get; set; }
    }
}