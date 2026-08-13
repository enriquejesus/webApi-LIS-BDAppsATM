using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasProvinsumo
{
    public int IdLocalidad { get; set; }

    public string IdInsumo { get; set; } = null!;

    public int IdProveedor { get; set; }

    public string EstadoInsumo { get; set; } = null!;

    public decimal Precio { get; set; }

    public decimal Descuento { get; set; }

    public decimal Preciofinal { get; set; }

    public DateTime? FUltimaCompra { get; set; }

    public int? RanqCalProd { get; set; }

    public int? RanqFinal { get; set; }

    public string? ParteProv1 { get; set; }

    public string? ParteProv2 { get; set; }

    public string? ParteProv3 { get; set; }

    public string? ParteProv4 { get; set; }

    public string? ParteProv5 { get; set; }

    public DateTime? FUltimaCotizacion { get; set; }

    public decimal? PrecioCotizacion { get; set; }

    public decimal? DescuentoCotizacion { get; set; }

    public decimal? PrecioFinalCotizacion { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal? TipoCambio { get; set; }

    public decimal? PrecioCotizacionEspecial { get; set; }

    public virtual ICollection<ComprasHistoricoPrecio> ComprasHistoricoPrecios { get; set; } = new List<ComprasHistoricoPrecio>();

    public virtual ComprasProvlocalidad ComprasProvlocalidad { get; set; } = null!;

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;
}
