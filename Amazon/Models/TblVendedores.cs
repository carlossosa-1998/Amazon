using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblVendedores
    {
        public int id_vendedor { get; set; } // FK a TblUsuarios
        public string rfc_empresa { get; set; }
        public string nombre_comercial { get; set; }
        public string sitio_web { get; set; }
        public decimal? comision_pactada { get; set; }
    }
}