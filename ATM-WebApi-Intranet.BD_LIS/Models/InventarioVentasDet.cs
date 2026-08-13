using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioVentasDet
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public DateTime FechaCompra { get; set; }

    public decimal? CantidadInsumo { get; set; }

    public decimal? CostoInventario { get; set; }

    public decimal? CostoVenta { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual InventarioVenta InventarioVenta { get; set; } = null!;
}
