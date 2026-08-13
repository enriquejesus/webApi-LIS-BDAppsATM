using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentacontratoRenglon
{
    public int IdRentacontrato { get; set; }

    public int Consecutivo { get; set; }

    public int IdRentaconcepto { get; set; }

    public decimal DifMaxima { get; set; }

    public decimal MontoPrecio { get; set; }

    public int Um { get; set; }

    public int Tipo { get; set; }

    public virtual TercerosRentaconcepto IdRentaconceptoNavigation { get; set; } = null!;

    public virtual TercerosRentacontrato IdRentacontratoNavigation { get; set; } = null!;
}
