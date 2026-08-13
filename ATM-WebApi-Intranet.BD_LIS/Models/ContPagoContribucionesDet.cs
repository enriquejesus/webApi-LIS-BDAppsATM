using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPagoContribucionesDet
{
    public int IdRenglon { get; set; }

    public int IdPago { get; set; }

    public int IdConcepto { get; set; }

    public decimal? MontoConcepto { get; set; }

    public string? ReferenciaConcepto { get; set; }

    public virtual ContPagoContribucionesConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual ContPagoContribucione IdPagoNavigation { get; set; } = null!;
}
