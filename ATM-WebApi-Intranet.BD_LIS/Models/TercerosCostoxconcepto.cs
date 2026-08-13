using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCostoxconcepto
{
    public string? NumLinea { get; set; }

    public string? NombreLinea { get; set; }

    public string? NombreConcepto { get; set; }

    public decimal? MontoTot { get; set; }

    public int? IdArea { get; set; }

    public int? IdTercero { get; set; }

    public int? IdLinea { get; set; }

    public int? IdRentaconcepto { get; set; }

    public DateTime? Fecha { get; set; }
}
