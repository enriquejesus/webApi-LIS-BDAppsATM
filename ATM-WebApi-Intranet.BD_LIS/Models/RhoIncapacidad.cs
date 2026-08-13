using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoIncapacidad
{
    public int IdIncapacidad { get; set; }

    public string? NumIncapacidad { get; set; }

    public int IdArea { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaInicial { get; set; }

    public DateTime? FechaFinal { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaReinicio { get; set; }

    public int? IdTipoIncapacidad { get; set; }

    public decimal? MontoPago { get; set; }

    public int? DiasPagar { get; set; }

    public string? FolioIncapacidad { get; set; }

    public string Estatus { get; set; } = null!;

    public string Liquidado { get; set; } = null!;

    public decimal Imss { get; set; }

    public decimal Ispt { get; set; }

    public decimal Infonavit { get; set; }

    public int? LiqIsp { get; set; }

    public int? LiqImss { get; set; }

    public int? LiqInfonavit { get; set; }

    public DateTime? FechaLiq { get; set; }

    public int? AreaLiq { get; set; }
}
