using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoAbono
    {
        public int IdAbono { get; set; }
        public int IdMovimiento { get; set; }
        public int? IdCosto { get; set; }

        public decimal MontoAbonado { get; set; }
        public string Concepto { get; set; } = null!;
        public string? Referencia { get; set; }

        public DateTime FechaAbono { get; set; }
        public int IdPersonalRegistro { get; set; }
        public string NombrePersonalRegistro { get; set; } = null!;
        public string? Comentario { get; set; }

        public virtual MovimientosPatio Movimiento { get; set; } = null!;
        public virtual MovimientoCostos? Costo { get; set; }
    }
}
