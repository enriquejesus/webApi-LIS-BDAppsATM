using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrden
{
    public int IdAreaOrden { get; set; }

    public int IdOrdenCompra { get; set; }

    public int IdProveedor { get; set; }

    public string? DireccionEmbarque { get; set; }

    public string? Contacto { get; set; }

    public string? Observaciones { get; set; }

    public string? ObsColocada { get; set; }

    public string? ObsCanceloCerro { get; set; }

    public int? IdLocalidad { get; set; }

    public int? IdTipoorden { get; set; }

    public int? IdDepto { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public DateTime? FechaOrden { get; set; }

    public DateTime? FAprobada { get; set; }

    public DateTime? FCancelada { get; set; }

    public DateTime? FRecibida { get; set; }

    public DateTime? FCompletada { get; set; }

    public int? Porcentajefianza { get; set; }

    public DateTime? FCanceloCerro { get; set; }

    public DateTime? FColocada { get; set; }

    public int? IdFacturar { get; set; }

    public DateTime? FAnticipo { get; set; }

    public int? ViaEmbarque { get; set; }

    public decimal? Anticipo { get; set; }

    public int? ReqFianza { get; set; }

    public int? Controlinsumo { get; set; }

    public int? Medio { get; set; }

    public decimal? ImporteSubtotal { get; set; }

    public int? IdTipoPago { get; set; }

    public int? Plazo { get; set; }

    public decimal? OtrosGastos { get; set; }

    public decimal? Flete { get; set; }

    public decimal? Iva { get; set; }

    public decimal? Descuento { get; set; }

    public decimal? Tua { get; set; }

    public decimal? Isr { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal? TipoCambio { get; set; }

    public decimal? ImporteTotal { get; set; }

    public decimal? ImporteIva { get; set; }

    public int? RecibirParcial { get; set; }

    public int? PagoParcial { get; set; }

    public int? MotivoCancelacion { get; set; }

    public int? Estado { get; set; }

    public int? IdPreaprobada { get; set; }

    public int? IdAprobada { get; set; }

    public int? IdCancelada { get; set; }

    public int? IdColocada { get; set; }

    public int? IdCanceloCerro { get; set; }

    public int? IdRecibida { get; set; }

    public int? IdCompletada { get; set; }

    public int? IdAreappto { get; set; }

    public int? IdTipoppto { get; set; }

    public int? IdRenglonppto { get; set; }

    public int? IdConceptoppto { get; set; }

    public int? Mesppto { get; set; }

    public int? IdProductoppto { get; set; }

    public int? IdSubtipoppto { get; set; }

    public int? IdTiponegocio { get; set; }

    public int? IdCanal { get; set; }

    public int? IdSubcanal { get; set; }

    public int? Mediocolocada { get; set; }

    public string? Obscolocada { get; set; }

    public int? IdRazon { get; set; }

    public int? IdLibreabordo { get; set; }

    public int? IdCondpago { get; set; }

    public int? IdMotivodevo { get; set; }

    public int? Generarorden { get; set; }

    public string? Obsotrosgastos { get; set; }

    public string? Obsmotivodevo { get; set; }

    public decimal? FleteRetencion { get; set; }

    public decimal? MontoIeps { get; set; }

    public decimal? FactorIeps { get; set; }

    public int? FactorRetencion { get; set; }

    public string? IdIngreso { get; set; }

    public string Factura { get; set; } = null!;

    public int IdCompania { get; set; }

    public int? DescAplica { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? EsEditable { get; set; }

    public int? OrdenClonada { get; set; }

    public decimal FactorRetencionResico { get; set; }

    public decimal ImporteRetencionResico { get; set; }

    public decimal? FactorImpuestoCedular { get; set; }

    public decimal? ImporteImpuestoCedular { get; set; }

    public bool? AplicaResico { get; set; }

    public bool? AplicaCedular { get; set; }

    public bool? Confirmada { get; set; }

    public string? FolioFactura { get; set; }

    public DateTime? FechaFactura { get; set; }

    public virtual ICollection<ComprasOrdenDetalle> ComprasOrdenDetalles { get; set; } = new List<ComprasOrdenDetalle>();

    public virtual ICollection<ComprasOrdenautorizo> ComprasOrdenautorizos { get; set; } = new List<ComprasOrdenautorizo>();

    public virtual ICollection<ComprasOrdenestado> ComprasOrdenestados { get; set; } = new List<ComprasOrdenestado>();

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;
}
