using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioRecepcion
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public int? IdAreaOrden { get; set; }

    public int IdOrdenCompra { get; set; }

    public DateTime? Fecha { get; set; }

    public string? IdIngreso { get; set; }

    public int? IdRecibio { get; set; }

    public string? IdFactura { get; set; }

    public DateTime FechaFactura { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public int? IdProveedor { get; set; }

    public string? Stock { get; set; }

    public int? IdValeSalida { get; set; }

    public int? IdElaboro { get; set; }

    public string? NoGuia { get; set; }

    public string? Observaciones { get; set; }

    public string? OrdenCompraReal { get; set; }

    public decimal? Iva { get; set; }

    public string? PoOrdenId { get; set; }

    public string? PoRecepId { get; set; }

    public decimal? IdPeriodo { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? NumProveedor { get; set; }

    public string? NomProveedor { get; set; }

    public string? Segment1 { get; set; }

    public decimal? CostoImportacion { get; set; }

    public string? CondicionesPedido { get; set; }

    public decimal? TipoCargo { get; set; }

    public int? IdAreaCargo { get; set; }

    public int? IdAlmacenCargo { get; set; }

    public int? IdLocalidad { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal TipoCambio { get; set; }

    public string? NumRecibio { get; set; }

    public string? NoPoliza { get; set; }

    public decimal? Flete { get; set; }

    public decimal? FleteRetencion { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? Consideraconsulta { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public decimal? OtrosGastos { get; set; }

    public decimal? MontoIeps { get; set; }

    public int? Entparcial { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public decimal FactorRetencionResico { get; set; }

    public decimal ImporteRetencionResico { get; set; }

    public int? AreaEmpresaConsume { get; set; }

    public string? PermisoTransporte { get; set; }

    public string? ClaveDeVehiculo { get; set; }

    public decimal? TarifaDeTransporte { get; set; }

    public string? CfdiTransporte { get; set; }

    public int IdAutoconsumoDestino { get; set; }

    public decimal? FactorImpuestoCedular { get; set; }

    public decimal? ImporteImpuestoCedular { get; set; }

    public virtual ICollection<AlmacenRegEvalProveedor> AlmacenRegEvalProveedors { get; set; } = new List<AlmacenRegEvalProveedor>();

    public virtual ICollection<InventarioRecepcionDet> InventarioRecepcionDets { get; set; } = new List<InventarioRecepcionDet>();
}
