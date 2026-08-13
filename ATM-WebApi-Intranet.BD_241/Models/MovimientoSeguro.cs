using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoSeguro
    {
        public int IdSeguro { get; set; }
        public int IdMovimiento { get; set; }

        public decimal CostoEstimado { get; set; }
        public DateTime? FechaSolicitud { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public bool Aprobado { get; set; }
        public int? IdPersonalGerenteCalidad { get; set; }
        public string? NombrePersonalGerenteCalidad { get; set; }
        public string? ComentarioGerente { get; set; }

        public virtual MovimientosPatio Movimiento { get; set; } = null!;
    }
}
