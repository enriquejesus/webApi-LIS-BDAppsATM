using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoDescuento
    {
        public int IdDescuento { get; set; }
        public int IdMovimiento { get; set; }

        // Datos de RH (Referencia)
        public string? NumeroReferenciaRH { get; set; }
        public DateTime? FechaGeneracionRH { get; set; }
        public int? IdPersonalRH { get; set; }
        public string? NombrePersonalRH { get; set; }
        public string? ComentarioRH { get; set; }

        // Datos de Liquidaciones (Aplicación real)
        public decimal MontoDescuento { get; set; }
        public string? ConceptoDescuento { get; set; }
        public string? PeriodoNomina { get; set; }
        public bool Aplicado { get; set; }
        public DateTime? FechaAplicacion { get; set; }
        public int? IdPersonalLiquidaciones { get; set; }
        public string? NombrePersonalLiquidaciones { get; set; }
        public string? ComentarioLiquidaciones { get; set; }

        // Estado
        public string Estatus { get; set; } = null!; // "PENDIENTE_RH", "EN_LIQUIDACIONES", "APLICADO", "RECHAZADO"
        public DateTime? FechaActualizacion { get; set; }

        public virtual MovimientosPatio Movimiento { get; set; } = null!;
    }
}
