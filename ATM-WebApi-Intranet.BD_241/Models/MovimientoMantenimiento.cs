using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoMantenimiento
    {
        public int IdMantenimiento { get; set; }
        public int IdMovimiento { get; set; }

        public int IdOpcionMantenimiento { get; set; }
        public string? Comentario { get; set; }
        public decimal CostoPieza { get; set; }
        public bool AtribuibleOperacion { get; set; }
        public decimal CostoTotal { get; set; }

        public DateTime FechaMantenimiento { get; set; }
        public int IdPersonalMantenimiento { get; set; }
        public string NombrePersonalMantenimiento { get; set; } = null!;

        public virtual MovimientosPatio Movimiento { get; set; } = null!;
    }
}
