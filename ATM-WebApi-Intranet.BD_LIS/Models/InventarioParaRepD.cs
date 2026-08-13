using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioParaRepD
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public int Renglon { get; set; }

    public string EstadoInsumo { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public decimal? CantidadEntregada { get; set; }

    public decimal? PrecioSalida { get; set; }

    public string? Renovado { get; set; }

    public decimal? CantidadRecibida { get; set; }

    public decimal? CostoRefacciones { get; set; }

    public string? DescripcionInsumo { get; set; }

    public decimal? PoLocationDepto2 { get; set; }

    public string? Observaciones { get; set; }

    public int? GrupoContable { get; set; }

    public int? IdRecepfact { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual InventarioParaReparar InventarioParaReparar { get; set; } = null!;
}
