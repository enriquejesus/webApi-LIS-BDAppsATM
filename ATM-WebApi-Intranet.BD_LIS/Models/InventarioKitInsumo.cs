using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioKitInsumo
{
    public int IdArea { get; set; }

    public int IdArticulo { get; set; }

    public int IdKit { get; set; }

    public string IdInsumo { get; set; } = null!;

    public decimal? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public virtual InventarioKit InventarioKit { get; set; } = null!;
}
