using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoOperadeudoTmp
{
    public int? IdDoc { get; set; }

    public int? IdArea { get; set; }

    public string? NoDoc { get; set; }

    public int? IdPersonal { get; set; }

    public decimal? MontoAdeudo { get; set; }

    public decimal? MontoPago { get; set; }

    public int? IdConcepto { get; set; }

    public string? DescAdeudo { get; set; }

    public int? TipoDoc { get; set; }

    public int? TipoAdeudo { get; set; }

    public int? CantidadLiq { get; set; }
}
