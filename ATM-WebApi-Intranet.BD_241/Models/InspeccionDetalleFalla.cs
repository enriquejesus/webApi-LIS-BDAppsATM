using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class InspeccionDetalleFalla
{
    public int IdDetalleFalla { get; set; }

    public int IdMovimiento { get; set; }

    public string EconomicoUnidad { get; set; } = null!;

    public int IdComponente { get; set; }

    public int IdFalla { get; set; }

    public string? Comentarios { get; set; }

    public byte[]? FotoEvidencia { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual CatComponentesInspeccion IdComponenteNavigation { get; set; } = null!;

    public virtual CatTiposFalla IdFallaNavigation { get; set; } = null!;

    public virtual MovimientosPatio IdMovimientoNavigation { get; set; } = null!;
}
