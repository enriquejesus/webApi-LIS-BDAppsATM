using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupIngresosSector
{
    public int IdSubsector { get; set; }

    public int IdIndicador { get; set; }

    public decimal? MontoFlete { get; set; }

    public int? IdIndicadorotros { get; set; }

    public string? Nombre { get; set; }

    public int? IdCliente { get; set; }

    public string? TipoCobro { get; set; }

    public decimal? Tarifa { get; set; }

    public decimal? MontoOtros { get; set; }

    public virtual PresupIndicador IdIndicadorNavigation { get; set; } = null!;

    public virtual TraficoSubsector IdSubsectorNavigation { get; set; } = null!;
}
