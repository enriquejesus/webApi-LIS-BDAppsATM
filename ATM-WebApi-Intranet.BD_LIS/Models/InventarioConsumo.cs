using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioConsumo
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public int? IdAreaOrden { get; set; }

    public int? IdOrdenCompra { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdElaboro { get; set; }

    public int? EdoDoc { get; set; }

    public int? IdAreaDestino { get; set; }

    public int? IdDeptoDestino { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdLocalidad { get; set; }

    public int? IdAutorizoSalida { get; set; }

    public int? TipoConsumo { get; set; }

    public int? UsoContable { get; set; }

    public int? EdoFactura { get; set; }

    public int? NoFacturacion { get; set; }

    public int? IdRecibio { get; set; }

    public int? TipoMtto { get; set; }

    public int? IdAreaOrdenmtto { get; set; }

    public int? IdAlmacenOrdenmtto { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdOrdenmtto { get; set; }

    public DateTime? Fecha { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public DateTime FechaFactura { get; set; }

    public decimal? Iva { get; set; }

    public decimal TipoCambio { get; set; }

    public string? IdIngreso { get; set; }

    public string? Observaciones { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdFactura { get; set; }

    public string? NoPoliza { get; set; }

    public string? OrdenCompraReal { get; set; }

    public string? TipoEquipo { get; set; }

    public decimal? Flete { get; set; }

    public decimal? FleteRetencion { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? Consideraconsulta { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public decimal? OtrosGastos { get; set; }

    public int? Entparcial { get; set; }

    public int IdCompania { get; set; }

    public string Placas { get; set; } = null!;

    public int? IdBasectrocosto { get; set; }

    public int? KmsAcumulados { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaOrden { get; set; }

    public int? IdMultiEmpresaOrdenmtto { get; set; }

    public int? IdMultiEmpresaDestino { get; set; }

    public decimal FactorRetencionResico { get; set; }

    public decimal ImporteRetencionResico { get; set; }

    public string? EstatusContpaq { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public decimal? FactorImpuestoCedular { get; set; }

    public decimal? ImporteImpuestoCedular { get; set; }

    public bool? AplicaResico { get; set; }

    public bool? AplicaCedular { get; set; }

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual ICollection<InventarioConsumoDet> InventarioConsumoDets { get; set; } = new List<InventarioConsumoDet>();
}
