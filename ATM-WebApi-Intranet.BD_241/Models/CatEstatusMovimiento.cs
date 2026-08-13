using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class CatEstatusMovimiento
    {
        public int IdEstatus { get; set; }
        public string NombreEstatus { get; set; } = null!;
        public string Etapa { get; set; } = null!;  // "INICIO", "TRAFICO", "MANTENIMIENTO", "SEGURO", "RH", "LIQUIDACION", "FIN"
        public int Orden { get; set; }
        public bool Activo { get; set; }
        public string? Descripcion { get; set; }
        public string? ColorHex { get; set; }  // Para UI: "#FF6B6B", "#4ECDC4", etc.

        // Relaciones
        public virtual ICollection<MovimientosPatio> Movimientos { get; set; } = new List<MovimientosPatio>();
    }
}
