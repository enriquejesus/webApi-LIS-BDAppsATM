using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosTipoPago
{
    public int IdTipoPago { get; set; }

    public string? Nombre { get; set; }

    public string? DescTipoPago { get; set; }

    public decimal? PorcentajeComision { get; set; }

    public decimal? FactorKms { get; set; }

    public virtual ICollection<TercerosRelacionpago> TercerosRelacionpagos { get; set; } = new List<TercerosRelacionpago>();

    public virtual ICollection<TercerosTipoPagoRutum> TercerosTipoPagoRuta { get; set; } = new List<TercerosTipoPagoRutum>();
}
