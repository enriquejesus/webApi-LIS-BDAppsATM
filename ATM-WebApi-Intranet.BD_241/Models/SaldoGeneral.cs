using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class SaldoGeneral
    {
        public int IdSaldo { get; set; }
        public string? IdOperador { get; set; }
        public string? IdUnidad { get; set; }

        public decimal SaldoActual { get; set; }
        public decimal SaldoPorCobrar { get; set; }
        public decimal SaldoPagado { get; set; }

        public DateTime FechaActualizacion { get; set; }
        public string? UltimoMovimientoReferencia { get; set; }

        public virtual ICollection<SaldoMovimientoDetalle> Detalles { get; set; } = new List<SaldoMovimientoDetalle>();
    }
}
