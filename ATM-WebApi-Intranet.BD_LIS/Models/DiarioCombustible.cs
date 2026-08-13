using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DiarioCombustible
{
    public string NoConsecutivo { get; set; } = null!;

    public int NoViaje { get; set; }

    public decimal CantidadComb { get; set; }

    public decimal MontoComb { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int IdAsignacion { get; set; }

    public string TipoComb { get; set; } = null!;

    public string? IdIngreso { get; set; }

    public string? Observaciones { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdRuta { get; set; }

    public string? DescRuta { get; set; }

    public int? IdSeguimiento { get; set; }

    public string? Operador { get; set; }

    public string StatusDocto { get; set; } = null!;
}
