using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoActualizacionMonto
    {
        public int IdActualizacion { get; set; }
        public int IdMovimiento { get; set; }
        public int? IdDescuento { get; set; }

        public int IdPersonalAgente { get; set; }
        public string NombrePersonalAgente { get; set; } = null!;

        public decimal MontoAnterior { get; set; }
        public decimal MontoNuevo { get; set; }
        public string Concepto { get; set; } = null!;
        public string? MotivoActualizacion { get; set; }

        public DateTime FechaActualizacion { get; set; }
        public bool EsConfirmacionFinal { get; set; }

        public virtual MovimientosPatio Movimiento { get; set; } = null!;
        public virtual MovimientoDescuento? Descuento { get; set; }
    }
}
