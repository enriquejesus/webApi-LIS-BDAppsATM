using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCombustibleIep
{
    public int Anio { get; set; }

    public int Mes { get; set; }

    public decimal? FactorIeps { get; set; }

    public string? Periodo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? TipoCombustible { get; set; }
}
