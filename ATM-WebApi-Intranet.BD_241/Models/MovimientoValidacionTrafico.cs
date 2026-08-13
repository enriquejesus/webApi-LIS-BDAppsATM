using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoValidacionTrafico
    {
        public int IdValidacion { get; set; }
        public int IdMovimiento { get; set; }

        public bool IncidenteConocido { get; set; }
        public string? ComentarioBreve { get; set; }
        public byte[]? EvidenciaCaptura { get; set; }
        public bool ValidacionFinalizada { get; set; }

        public DateTime FechaValidacion { get; set; }
        public int IdPersonalTrafico { get; set; }
        public string NombrePersonalTrafico { get; set; } = null!;

        public virtual MovimientosPatio Movimiento { get; set; } = null!;
    }
}
