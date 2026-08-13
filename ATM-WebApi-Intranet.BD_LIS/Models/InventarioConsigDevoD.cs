using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioConsigDevoD
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public string UmDevo { get; set; } = null!;

    public string UmCompra { get; set; } = null!;

    public decimal ConvUmdevo { get; set; }

    public string? VendorNum { get; set; }

    public virtual InventarioConsigDevo InventarioConsigDevo { get; set; } = null!;
}
