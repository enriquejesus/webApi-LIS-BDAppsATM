using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrdenalmacen
{
    public int IdAreaOrden { get; set; }

    public int IdOrdenCompra { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Renglonorden { get; set; }

    public int IdDocumento { get; set; }

    public int IdAreaalmacen { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public DateTime? Fechadoc { get; set; }

    public decimal? CantidadRecibida { get; set; }

    public string? NoEconomico { get; set; }

    public string? IdTanque { get; set; }

    public int? IdValetanque { get; set; }
}
