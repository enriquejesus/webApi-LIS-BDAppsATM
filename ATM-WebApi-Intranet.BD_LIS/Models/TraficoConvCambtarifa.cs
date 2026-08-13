using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvCambtarifa
{
    public int IdCambtarifa { get; set; }

    public int IdCliente { get; set; }

    public int IdConvenio { get; set; }

    public int? IdArea { get; set; }

    public DateTime? FechaCambio { get; set; }

    public decimal TarifaAnt { get; set; }

    public decimal? TarifaNva { get; set; }

    public string TipoPagoAnt { get; set; } = null!;

    public string? TipoPagoNvo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? Borrado { get; set; }

    public virtual TraficoConvenio TraficoConvenio { get; set; } = null!;
}
