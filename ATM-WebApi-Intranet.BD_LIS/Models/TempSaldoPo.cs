using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TempSaldoPo
{
    public decimal? VendorNo { get; set; }

    public decimal? PoNo { get; set; }

    public decimal? RemNo { get; set; }

    public decimal? Planta { get; set; }

    public decimal? Almacen { get; set; }

    public DateTime? RemDate { get; set; }

    public string? Area { get; set; }

    public string? Cuenta { get; set; }

    public decimal? CveEdo { get; set; }

    public decimal? CveTipo { get; set; }

    public decimal? PlantaOrg { get; set; }

    public string? ReqNo { get; set; }

    public decimal? ItemNo { get; set; }

    public string? Uom { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? PrecioUnit { get; set; }

    public decimal? Iva { get; set; }

    public decimal? Dscto { get; set; }

    public decimal? CostoReal { get; set; }

    public decimal? Unidad { get; set; }

    public decimal? CantOrdenada { get; set; }

    public string? Afectado { get; set; }
}
