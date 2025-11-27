using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblMetodosPagos
    {
        public int id_metodo_pago { get; set; }
        public int id_cliente { get; set; }
        public string tipo_tarjeta { get; set; }
        public string ultimos_cuatro { get; set; } // CHAR(4)
        public string token_pasarela { get; set; }
        public string fecha_expiracion { get; set; }
    }
}