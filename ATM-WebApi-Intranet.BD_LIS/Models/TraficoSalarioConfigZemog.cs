using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalarioConfigZemog
{
    public int IdConfigZemog { get; set; }

    public int IdArea { get; set; }

    public decimal? Porcentaje6m { get; set; }

    public decimal? Porcentaje1a { get; set; }

    public decimal? Porcentaje2a { get; set; }

    public decimal? Porcentaje3a { get; set; }

    public decimal? PorcentajeBase { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaDeshabilitado { get; set; }

    public bool? Status { get; set; }

    public decimal Porcentaje3m { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;
}
