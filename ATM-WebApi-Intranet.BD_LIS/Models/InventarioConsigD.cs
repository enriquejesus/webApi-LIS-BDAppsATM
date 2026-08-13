using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioConsigD
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public decimal? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public string? UmRecep { get; set; }

    public string? UmCompra { get; set; }

    public decimal? ConvUmrecep { get; set; }

    public decimal CostoEstandar { get; set; }

    public virtual InventarioConsignacion InventarioConsignacion { get; set; } = null!;
}
