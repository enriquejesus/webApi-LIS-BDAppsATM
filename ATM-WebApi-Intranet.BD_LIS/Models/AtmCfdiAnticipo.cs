using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmCfdiAnticipo
{
    public string Anticipo { get; set; } = null!;

    public string? UnidadA { get; set; }

    public string StatusA { get; set; } = null!;

    public string? NumGuiaAsignado { get; set; }

    public DateTime FechaGuia { get; set; }

    public decimal Subtotal { get; set; }

    public decimal IvaGuia { get; set; }

    public decimal MontoRetencion { get; set; }

    public string? Pacc { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? StatusP { get; set; }

    public decimal? SubtotalP { get; set; }

    public decimal? IvaGuiaP { get; set; }

    public decimal? MontoRetencioP { get; set; }

    public string? IdIngreso { get; set; }

    public string? IdUnidad { get; set; }
}
