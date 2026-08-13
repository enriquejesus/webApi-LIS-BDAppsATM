using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoCostos
    {
        public int IdCosto { get; set; }
        public int IdMovimiento { get; set; }

        public decimal CostoMantenimientoPiezas { get; set; }
        public decimal CostoManoObra { get; set; }
        public decimal CostoSeguro { get; set; }
        public decimal CostoOperacional { get; set; }
        public decimal CostoOperador { get; set; }

        public decimal Subtotal { get; set; }
        public decimal Iva { get; set; }
        public decimal TotalGeneral { get; set; }

        public bool ParcialmenteLiquidado { get; set; }
        public bool TotalmenteLiquidado { get; set; }
        public DateTime? FechaLiquidacionParcial { get; set; }
        public DateTime? FechaLiquidacionTotal { get; set; }

        public decimal SaldoPendiente { get; set; }
        public decimal MontoPagado { get; set; }

        public virtual MovimientosPatio Movimiento { get; set; } = null!;
        public virtual ICollection<MovimientoAbono> Abonos { get; set; } = new List<MovimientoAbono>();
    }
}
