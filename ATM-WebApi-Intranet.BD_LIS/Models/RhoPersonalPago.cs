using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPersonalPago
{
    public int IdPago { get; set; }

    public int? IdAdeudo { get; set; }

    public string? ReferenciaPago { get; set; }

    public DateTime? FechaPago { get; set; }

    public decimal? MontoPago { get; set; }

    public int? IdArealiq { get; set; }

    public int? NoLiq { get; set; }

    public int? Linea { get; set; }

    public int OrigenPago { get; set; }

    public virtual RhoPersonalAdeudo? IdAdeudoNavigation { get; set; }
}
