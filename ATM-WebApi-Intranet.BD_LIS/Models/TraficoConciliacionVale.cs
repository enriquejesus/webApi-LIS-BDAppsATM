using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConciliacionVale
{
    public int IdConciliacion { get; set; }

    public int IdProveedor { get; set; }

    public string Factura { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string? Estatus { get; set; }

    public decimal? Iva { get; set; }

    public string? TipoComision { get; set; }

    public decimal? Comision { get; set; }

    public decimal? SubtotalVales { get; set; }

    public decimal? MontoTotal { get; set; }

    public DateTime? FechaUltAct { get; set; }

    public int? IdArea { get; set; }

    public virtual GeneralArea? IdAreaNavigation { get; set; }

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;

    public virtual ICollection<TraficoRenglonConciliacionVale> TraficoRenglonConciliacionVales { get; set; } = new List<TraficoRenglonConciliacionVale>();
}
