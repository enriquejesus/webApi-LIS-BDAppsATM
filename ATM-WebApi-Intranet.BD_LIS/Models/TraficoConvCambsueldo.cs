using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvCambsueldo
{
    public int IdCambsueldo { get; set; }

    public int? IdCliente { get; set; }

    public int? IdConvenio { get; set; }

    public int? IdArea { get; set; }

    public DateTime? FechaCambio { get; set; }

    public decimal? ConvAnt { get; set; }

    public decimal? ConvNvo { get; set; }

    public string? TipoPagoAnt { get; set; }

    public string? TipoPagoNvo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? Borrado { get; set; }
}
