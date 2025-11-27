using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblAtributosVariantes
    {
        public int id_atributo { get; set; }
        public int id_variante { get; set; }
        public string nombre_atributo { get; set; }
        public string valor_atributo { get; set; }
    }
}