using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoCuentasRegiman
{
    public int IdRegimen { get; set; }

    public decimal? Entrada1 { get; set; }

    public decimal? Entrada2 { get; set; }

    public decimal? Entrada3 { get; set; }

    public decimal? Entrada4 { get; set; }

    public decimal? Entrada5 { get; set; }

    public decimal? Entrada6 { get; set; }

    public decimal? Entrada7 { get; set; }

    public decimal? Entrada8 { get; set; }

    public decimal? Entrada9 { get; set; }

    public decimal? Entrada10 { get; set; }

    public decimal? Entrada11 { get; set; }

    public decimal? Entrada12 { get; set; }

    public decimal? Entrada13 { get; set; }

    public decimal? Salida1 { get; set; }

    public decimal? Salida2 { get; set; }

    public decimal? Salida3 { get; set; }

    public decimal? Salida4 { get; set; }

    public decimal? Salida5 { get; set; }

    public decimal? Salida6 { get; set; }

    public decimal? Salida7 { get; set; }

    public decimal? Salida8 { get; set; }

    public decimal? Salida9 { get; set; }

    public decimal? Salida10 { get; set; }

    public decimal? Salida11 { get; set; }

    public decimal? Salida12 { get; set; }

    public decimal? Salida13 { get; set; }

    public string DescripcionRegimen { get; set; } = null!;

    public string DescripcionCortaRegimen { get; set; } = null!;

    public int TipoMov { get; set; }

    public string Status { get; set; } = null!;

    public string? Organizacion { get; set; }

    public int? IdArea { get; set; }

    public string Cuenta { get; set; } = null!;

    public virtual GeneralArea? IdAreaNavigation { get; set; }
}
