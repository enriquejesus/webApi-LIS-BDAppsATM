using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CombTanque
{
    public int IdArea { get; set; }

    public string IdTanque { get; set; } = null!;

    public string? DescTanque { get; set; }

    public int? IdAlmacen { get; set; }

    public decimal? Capacidad { get; set; }

    public string? TipoCombustible { get; set; }

    public decimal? NivelActual { get; set; }

    public DateTime? FechaNivel { get; set; }

    public decimal? ContadorActual { get; set; }

    public DateTime? FechaContador { get; set; }

    public string? IdInsumo { get; set; }
}
