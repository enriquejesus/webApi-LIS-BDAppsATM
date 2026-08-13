using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioReparada
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public int? IdValeSalida { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string? Observaciones { get; set; }

    public string IdTipo { get; set; } = null!;

    public string? IdFactura { get; set; }

    public DateTime FechaFactura { get; set; }

    public int EdoDoc { get; set; }

    public DateTime FechaEdoDoc { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdRecibio { get; set; }

    public int? IdAreaOrden { get; set; }

    public int? IdOrdenCompra { get; set; }

    public decimal Iva { get; set; }

    public int TipoOrden { get; set; }

    public int FueReparado { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? PoOrdenId { get; set; }

    public string? PoRecepId { get; set; }

    public decimal? IdPeriodo { get; set; }

    public string? NumAutorizo { get; set; }

    public string? NomAutorizo { get; set; }

    public string? NumRecibio { get; set; }

    public string? NomRecibio { get; set; }

    public string? NomProveedor { get; set; }

    public decimal? TipoCargo { get; set; }

    public int? IdLocalidad { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal TipoCambio { get; set; }

    public string? NoPoliza { get; set; }

    public decimal? Flete { get; set; }

    public decimal? FleteRetencion { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? Consideraconsulta { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public decimal? OtrosGastos { get; set; }

    public int? Entparcial { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaOrden { get; set; }

    public decimal FactorRetencionResico { get; set; }

    public decimal ImporteRetencionResico { get; set; }

    public decimal? FactorImpuestoCedular { get; set; }

    public decimal? ImporteImpuestoCedular { get; set; }

    public virtual ICollection<InventarioReparadasDet> InventarioReparadasDets { get; set; } = new List<InventarioReparadasDet>();
}
