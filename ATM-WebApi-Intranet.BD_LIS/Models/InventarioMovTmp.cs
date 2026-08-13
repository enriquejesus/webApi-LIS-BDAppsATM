using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioMovTmp
{
    public int? CuentaMayor { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdTipoGasto { get; set; }

    public int? IdCentroCosto { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? CantidadInsumo { get; set; }

    public decimal? Precio { get; set; }

    public string? Descripcion { get; set; }
}
