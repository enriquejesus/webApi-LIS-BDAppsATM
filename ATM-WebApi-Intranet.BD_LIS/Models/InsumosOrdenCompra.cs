using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InsumosOrdenCompra
{
    public decimal IdArea { get; set; }

    public decimal IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public decimal Consignacion { get; set; }

    public decimal? PrecioLista { get; set; }

    public string? ConsignacionNum { get; set; }
}
