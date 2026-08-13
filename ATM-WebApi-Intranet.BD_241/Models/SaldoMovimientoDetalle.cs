using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class SaldoMovimientoDetalle
    {
        public int IdDetalle { get; set; }
        public int IdSaldo { get; set; }
        public int IdMovimiento { get; set; }

        public decimal MontoAfectado { get; set; }
        public string TipoAfectacion { get; set; } = null!; // "CARGO", "ABONO", "DESCUENTO"
        public DateTime FechaAfectacion { get; set; }
        public string? Concepto { get; set; }

        public virtual SaldoGeneral Saldo { get; set; } = null!;
        public virtual MovimientosPatio Movimiento { get; set; } = null!;
    }
}
