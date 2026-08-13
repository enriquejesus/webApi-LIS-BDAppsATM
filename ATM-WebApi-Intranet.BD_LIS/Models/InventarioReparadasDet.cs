using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioReparadasDet
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public int Renglon { get; set; }

    public string EstadoInsumo { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public decimal CantidadRecibida { get; set; }

    public decimal PrecioEntrada { get; set; }

    public string? Renovado { get; set; }

    public decimal? Profundidad { get; set; }

    public decimal CostoRefacciones { get; set; }

    public int? FueReparado { get; set; }

    public decimal? PoLineNum { get; set; }

    public string? PoUmCompra { get; set; }

    public string? PoDescInsumo { get; set; }

    public decimal? PoLineId { get; set; }

    public string? UmRecepcion { get; set; }

    public decimal? PoRecepLine { get; set; }

    public string? Observaciones { get; set; }

    public int? GrupoContable { get; set; }

    public decimal CantidadDevuelta { get; set; }

    public int? IdRecepfact { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? TipoOperacion { get; set; }

    public int? ApRenovado { get; set; }

    public int? ApSeccionado { get; set; }

    public int? ApReparacion { get; set; }

    public decimal? CostoRenovado { get; set; }

    public decimal? CostoSeccionado { get; set; }

    public decimal? CostoReparacion { get; set; }

    public string? IdMarcaRenovado { get; set; }

    public int? IdModeloRenovado { get; set; }

    public int? IdMedidaRenovado { get; set; }

    public string? ObservLlantas { get; set; }

    public int? IdProveedor { get; set; }

    public string? FactLlantas { get; set; }

    public int? IdCondicion { get; set; }

    public virtual InventarioReparada InventarioReparada { get; set; } = null!;
}
