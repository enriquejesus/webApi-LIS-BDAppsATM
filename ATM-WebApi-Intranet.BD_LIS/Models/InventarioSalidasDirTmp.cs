using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioSalidasDirTmp
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public decimal CantidadInsumo { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal? CantidadSurtida { get; set; }
}
