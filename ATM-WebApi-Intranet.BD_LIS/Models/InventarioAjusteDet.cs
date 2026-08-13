using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAjusteDet
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public DateTime FechaCompra { get; set; }

    public decimal? CantidadAnterior { get; set; }

    public decimal? CantidadNueva { get; set; }

    public int? TipoAjuste { get; set; }

    public decimal? Costo { get; set; }

    public decimal? IdPeriodo { get; set; }

    public virtual InventarioAjuste InventarioAjuste { get; set; } = null!;
}
