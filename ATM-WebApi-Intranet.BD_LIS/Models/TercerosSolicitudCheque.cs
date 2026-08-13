using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosSolicitudCheque
{
    public int IdSolicitudCheque { get; set; }

    public DateTime FechaSolicitudCheque { get; set; }

    public string? Observaciones { get; set; }

    public string NumTercero { get; set; } = null!;

    public int IdTercero { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public decimal MontoSolicitud { get; set; }

    public string NumSolicitudCheque { get; set; } = null!;

    public string? IdIngreso { get; set; }

    public string? Status { get; set; }

    public virtual TercerosTercero IdTerceroNavigation { get; set; } = null!;

    public virtual ICollection<TercerosRenglonPagoTercero> TercerosRenglonPagoTerceros { get; set; } = new List<TercerosRenglonPagoTercero>();
}
