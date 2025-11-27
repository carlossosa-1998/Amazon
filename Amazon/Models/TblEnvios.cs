using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amazon.Models
{
    public class TblEnvios
    {
        public int id_envio { get; set; }
        public int id_pedido { get; set; }
        public string empresa_logistica { get; set; }
        public string numero_guia { get; set; }
        public DateTime? fecha_despacho { get; set; }
        public DateTime? fecha_entrega_estimada { get; set; }
        public DateTime? fecha_entrega_real { get; set; }
        public string estado_envio { get; set; }
    }
}