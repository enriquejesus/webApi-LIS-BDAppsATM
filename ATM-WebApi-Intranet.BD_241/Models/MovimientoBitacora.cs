using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    public partial class MovimientoBitacora
    {
        public int IdBitacora { get; set; }
        public int IdMovimiento { get; set; }

        public int IdEstatusAnterior { get; set; }
        public int IdEstatusNuevo { get; set; }

        public int IdPersonalResponsable { get; set; }
        public string NombrePersonalResponsable { get; set; } = null!;

        public DateTime FechaCambio { get; set; }
        public string? Comentario { get; set; }
        public string? EvidenciaBase64 { get; set; }
        public string? Motivo { get; set; }
        public string? DatosAdicionalesJson { get; set; }

        // Relaciones
        public virtual MovimientosPatio Movimiento { get; set; } = null!;
        public virtual CatEstatusMovimiento EstatusAnteriorNavigation { get; set; } = null!;
        public virtual CatEstatusMovimiento EstatusNuevoNavigation { get; set; } = null!;
    }
}
