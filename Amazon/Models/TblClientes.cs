using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblClientes
    {
        public int id_cliente { get; set; } // FK a TblUsuarios
        public string nivel_fidelidad { get; set; }
        public int? saldo_puntos { get; set; }
    }
}