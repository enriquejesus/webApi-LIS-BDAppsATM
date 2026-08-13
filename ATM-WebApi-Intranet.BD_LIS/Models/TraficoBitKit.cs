using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoBitKit
{
    public int IdBitkit { get; set; }

    public string NoKit { get; set; } = null!;

    public DateTime FechaCambio { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRem1 { get; set; }

    public string? IdRem2 { get; set; }

    public string? IdDolly { get; set; }

    public string? Lugar { get; set; }

    public string? Motivo { get; set; }

    public int IdFlota { get; set; }

    public int TipoRegistro { get; set; }

    public DateTime? FechaVenc { get; set; }

    public DateTime? FechaCalib { get; set; }

    public decimal? CapEquipo { get; set; }

    public int Status { get; set; }
}
