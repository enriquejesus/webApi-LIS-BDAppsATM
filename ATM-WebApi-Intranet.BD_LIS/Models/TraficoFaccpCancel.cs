using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFaccpCancel
{
    public int IdFaccpcancel { get; set; }

    public string NumCartaPorte { get; set; } = null!;

    public string NumFactura { get; set; } = null!;

    public int IdAreafact { get; set; }

    public int NoGuiafact { get; set; }

    public DateTime FechaCancel { get; set; }

    public DateTime FechaFactura { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public decimal Flete { get; set; }

    public decimal FleteBruto { get; set; }

    public int NoViaje { get; set; }

    public int IdAreacp { get; set; }

    public int NoGuiacp { get; set; }
}
