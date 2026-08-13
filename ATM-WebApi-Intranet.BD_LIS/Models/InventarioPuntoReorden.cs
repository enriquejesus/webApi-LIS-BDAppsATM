using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioPuntoReorden
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public decimal? CantidadMinima { get; set; }

    public decimal? CantidadMaxima { get; set; }

    public decimal? Reorden { get; set; }

    public int? Dias { get; set; }
}
