using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPersonalPercepcion
{
    public int IdPercepcion { get; set; }

    public int? IdArea { get; set; }

    public int? IdPersonal { get; set; }

    public DateTime? FechaPercepcion { get; set; }

    public int? IdTipoPercepcion { get; set; }

    public decimal? MontoPercepcion { get; set; }

    public decimal? MontoPago { get; set; }

    public DateTime? FechaPago { get; set; }

    public int? Ano { get; set; }

    public int? IdFolio { get; set; }
}
