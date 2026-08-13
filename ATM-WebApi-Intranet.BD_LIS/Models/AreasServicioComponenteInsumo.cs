using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AreasServicioComponenteInsumo
{
    public int Id { get; set; }

    public int IdAreaTaller { get; set; }

    public int IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string? InsumoEstado { get; set; }

    public int? Consignacion { get; set; }

    public string IdComponente { get; set; } = null!;

    public string? IdServicio { get; set; }

    public virtual MttoComponente IdComponenteNavigation { get; set; } = null!;

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual InventarioAlmacen? InventarioAlmacen { get; set; }
}
