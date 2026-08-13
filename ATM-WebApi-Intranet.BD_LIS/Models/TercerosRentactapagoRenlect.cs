using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentactapagoRenlect
{
    public int IdRentactapago { get; set; }

    public int Consecutivo { get; set; }

    public int? IdRentadoc { get; set; }

    public int? ConsecRentadoc { get; set; }

    public int IdRentaconcepto { get; set; }

    public decimal DifMaxima { get; set; }

    public string? Ref { get; set; }

    public decimal LecturaInicial { get; set; }

    public decimal LecturaFinal { get; set; }

    public decimal MontoPrecio { get; set; }

    public int Um { get; set; }

    public int Tipo { get; set; }

    public decimal MontoIva { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal MontoTotal { get; set; }

    public virtual TercerosRentaconcepto IdRentaconceptoNavigation { get; set; } = null!;

    public virtual TercerosRentactapago IdRentactapagoNavigation { get; set; } = null!;

    public virtual TercerosRentadocRenglon? TercerosRentadocRenglon { get; set; }
}
