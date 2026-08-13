using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAlmacenKitsInsumo
{
    public int IdKit { get; set; }

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string NombreKit { get; set; } = null!;

    public string? DescripcionKit { get; set; }

    public int EstatusKit { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public virtual ICollection<ComprasSolicitud> ComprasSolicituds { get; set; } = new List<ComprasSolicitud>();

    public virtual ICollection<InventarioAlmacenKitsInsumosDet> InventarioAlmacenKitsInsumosDets { get; set; } = new List<InventarioAlmacenKitsInsumosDet>();

    public virtual ICollection<InventarioSalidasDir> InventarioSalidasDirs { get; set; } = new List<InventarioSalidasDir>();
}
