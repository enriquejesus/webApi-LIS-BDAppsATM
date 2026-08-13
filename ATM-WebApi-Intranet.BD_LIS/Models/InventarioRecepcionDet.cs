using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioRecepcionDet
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public decimal? PoRecepLine { get; set; }

    public string? EstadoInsumo { get; set; }

    public decimal CantidadInsumo { get; set; }

    public decimal Costo { get; set; }

    public decimal CantidadDevuelta { get; set; }

    public string? PoDescInsumo { get; set; }

    public int? PoLineId { get; set; }

    public int? PoLineNum { get; set; }

    public string? UmRecepcion { get; set; }

    public string? PoUmCompra { get; set; }

    public decimal? ConvUmRecep { get; set; }

    public string? Segment1 { get; set; }

    public decimal? PorcImp { get; set; }

    public decimal? CostoImp { get; set; }

    public decimal? CostoOriginal { get; set; }

    public decimal? CantInsumoOriginal { get; set; }

    public int Renglon { get; set; }

    public string? Observaciones { get; set; }

    public int GrupoContable { get; set; }

    public string? NumFactura { get; set; }

    public int? IdRecepfact { get; set; }

    public decimal? Flete { get; set; }

    public decimal? FleteRetencion { get; set; }

    public int? IdConsigpc { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual InventarioRecepcion InventarioRecepcion { get; set; } = null!;
}
