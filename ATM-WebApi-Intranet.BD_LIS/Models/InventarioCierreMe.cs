using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioCierreMe
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdPeriodo { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal? CantidadInicio { get; set; }

    public decimal? CantidadEntradas { get; set; }

    public decimal? CostoInicio { get; set; }

    public decimal? UltimaCompraInicio { get; set; }

    public decimal? CantidadFinal { get; set; }

    public decimal CantidadSalidas { get; set; }

    public decimal? CostoFinal { get; set; }

    public decimal? UltimaCompraFin { get; set; }

    public int? TipoValuacion { get; set; }

    public int? IdArticulo { get; set; }

    public int? IdFamilia { get; set; }

    public int? IdSubfamilia { get; set; }

    public string? IdIngreso { get; set; }
}
