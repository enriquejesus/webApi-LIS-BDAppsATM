using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCombFact
{
    public int? IdProveedor { get; set; }

    public int IdCombfact { get; set; }

    public string NumFactura { get; set; } = null!;

    public DateTime FechaFactura { get; set; }

    public string? StatusFactura { get; set; }

    public decimal? Monto { get; set; }

    public decimal? Iva { get; set; }

    public int IdArea { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? IdRecepfact { get; set; }

    public decimal? MontoCombustible { get; set; }

    public decimal? IvaCombustible { get; set; }

    public decimal? SubtotalCombustible { get; set; }

    public decimal DifProveedor { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? Consideraconsulta { get; set; }

    public decimal MontoIeps { get; set; }

    public int? IdCompania { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public int IdProveedorVales { get; set; }

    public virtual TraficoProveedor? IdProveedorNavigation { get; set; }
}
