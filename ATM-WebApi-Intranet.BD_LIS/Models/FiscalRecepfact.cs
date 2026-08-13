using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalRecepfact
{
    public int IdRecepfact { get; set; }

    public int? TipoOrigen { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public int? IdCheque { get; set; }

    public int? IdPoliza { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? IdReposicion { get; set; }

    public int? IdArealiq { get; set; }

    public int? LiqComp { get; set; }

    public int? IdArealiqc { get; set; }

    public int? IdAreaPreliq { get; set; }

    public int? NoPreliq { get; set; }
}
