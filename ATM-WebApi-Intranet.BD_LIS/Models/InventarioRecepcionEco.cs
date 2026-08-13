using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioRecepcionEco
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? Costo { get; set; }
}
