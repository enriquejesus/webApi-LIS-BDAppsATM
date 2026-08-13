using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioCapa
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Cantidad { get; set; }

    public decimal CostoUnitario { get; set; }

    public string? ConceCapa { get; set; }

    public virtual InventarioAlmacen InventarioAlmacen { get; set; } = null!;
}
