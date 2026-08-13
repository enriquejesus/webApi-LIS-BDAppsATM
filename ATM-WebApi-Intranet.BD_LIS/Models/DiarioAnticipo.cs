using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DiarioAnticipo
{
    public int? NoAnticipo { get; set; }

    public int? NoViaje { get; set; }

    public DateTime? FechaAnticipo { get; set; }

    public decimal? MontoAnticipo { get; set; }

    public string? StatusAnticipo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOperador { get; set; }

    public string Nombre { get; set; } = null!;

    public int? IdAsignacion { get; set; }

    public int? IdRuta { get; set; }

    public string? DescRuta { get; set; }

    public int? IdSeguimiento { get; set; }
}
