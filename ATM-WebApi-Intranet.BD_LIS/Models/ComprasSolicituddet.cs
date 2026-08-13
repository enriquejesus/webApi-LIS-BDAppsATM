using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasSolicituddet
{
    public int IdAreasolicitud { get; set; }

    public int IdDeptosolicitud { get; set; }

    public int IdSolicitud { get; set; }

    public int Renglonsolicitud { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Estado { get; set; }

    public int Controlinsumo { get; set; }

    public int Tiposol { get; set; }

    public int? IdGpocomprador { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdProv1 { get; set; }

    public int? IdLocalidad1 { get; set; }

    public int? IdProv2 { get; set; }

    public int? IdLocalidad2 { get; set; }

    public int? IdProv3 { get; set; }

    public int? IdLocalidad3 { get; set; }

    public int? IdProv4 { get; set; }

    public int? IdLocalidad4 { get; set; }

    public int? IdProv5 { get; set; }

    public int? IdLocalidad5 { get; set; }

    public int? IdProvsel { get; set; }

    public int? IdLocalidadsel { get; set; }

    public int? IdAreaOrden { get; set; }

    public int? Renglonorden { get; set; }

    public int? IdOrdenCompra { get; set; }

    public DateTime FRequerida { get; set; }

    public DateTime? FUltCompra1 { get; set; }

    public DateTime? FUltCompra2 { get; set; }

    public DateTime? FUltCompra3 { get; set; }

    public DateTime? FUltCompra4 { get; set; }

    public DateTime? FUltCompra5 { get; set; }

    public DateTime? FUltComprasel { get; set; }

    public DateTime? FEntregasel { get; set; }

    public decimal CantidadSolicitada { get; set; }

    public decimal CantidadOrdenada { get; set; }

    public decimal? TipoCambio { get; set; }

    public decimal? Precio1 { get; set; }

    public decimal? Descuento1 { get; set; }

    public decimal? Preciofinal1 { get; set; }

    public decimal? Precio2 { get; set; }

    public decimal? Descuento2 { get; set; }

    public decimal? Preciofinal2 { get; set; }

    public decimal? Precio3 { get; set; }

    public decimal? Descuento3 { get; set; }

    public decimal? Preciofinal3 { get; set; }

    public decimal? Precio4 { get; set; }

    public decimal? Descuento4 { get; set; }

    public decimal? Preciofinal4 { get; set; }

    public decimal? Precio5 { get; set; }

    public decimal? Descuento5 { get; set; }

    public decimal? Preciofinal5 { get; set; }

    public decimal? Preciosel { get; set; }

    public decimal? Descuentosel { get; set; }

    public decimal? Preciofinalsel { get; set; }

    public string? Observaciones { get; set; }

    public string? Rechazo { get; set; }

    public string? IdComprador { get; set; }

    public string? NoEconomico { get; set; }

    public string? DescripcionComodin { get; set; }

    public string? UnidadMedida { get; set; }

    public string? Observaciones1 { get; set; }

    public string? Observaciones2 { get; set; }

    public string? Observaciones3 { get; set; }

    public string? Observaciones4 { get; set; }

    public string? Observaciones5 { get; set; }

    public DateTime? FechaCotiza1 { get; set; }

    public DateTime? FechaCotiza2 { get; set; }

    public DateTime? FechaCotiza3 { get; set; }

    public DateTime? FechaCotiza4 { get; set; }

    public DateTime? FechaCotiza5 { get; set; }

    public string? MarcaUnidad { get; set; }

    public string? ModeloUnidad { get; set; }

    public string? NombreMecanico { get; set; }

    public decimal? CantidadCancelada { get; set; }

    public int? IdMultiEmpresaSolicitud { get; set; }

    public string? ObservacionCotizacion { get; set; }

    public decimal? PrecioCotizacion1 { get; set; }

    public decimal? PrecioCotizacion2 { get; set; }

    public decimal? PrecioCotizacion3 { get; set; }

    public decimal? PrecioCotizacion4 { get; set; }

    public decimal? PrecioCotizacion5 { get; set; }

    public decimal? PrecioCotizacionsel { get; set; }

    public decimal? PrecioEstimado { get; set; }

    public string? UltimoProveedor { get; set; }

    public virtual ICollection<ComprasOrdensolicitud> ComprasOrdensolicituds { get; set; } = new List<ComprasOrdensolicitud>();

    public virtual ComprasSolicitud ComprasSolicitud { get; set; } = null!;

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;
}
