using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosTipoPagoRutum
{
    public int IdTipoPago { get; set; }

    public int IdConsecutivo { get; set; }

    public decimal? PorcentajeComision { get; set; }

    public int? IdRuta { get; set; }

    public virtual TercerosTipoPago IdTipoPagoNavigation { get; set; } = null!;
}
