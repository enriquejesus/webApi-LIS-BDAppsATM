using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioBienesSer
{
    public int IdArea { get; set; }

    public int IdVale { get; set; }

    public int? IdOrden { get; set; }

    public DateTime? FechaEntrada { get; set; }

    public DateTime? FechaSalida { get; set; }

    public DateTime? FechaPrometida { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdSolicito { get; set; }

    public int? IdProveedor { get; set; }

    public string? IdIngreso { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdCentroCosto { get; set; }

    public int Status { get; set; }

    public string? Especificacion { get; set; }

    public string? Factura { get; set; }

    public DateTime? FechaFactura { get; set; }

    public decimal PorcIva { get; set; }

    public decimal Iva { get; set; }

    public decimal PorcDesc { get; set; }

    public decimal MontoDesc { get; set; }

    public decimal MontoTotal { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public decimal MontoSubtotal { get; set; }

    public int? IdRecepfact { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public int? Consideraconsulta { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? IdIva { get; set; }

    public decimal IvaMonOste { get; set; }

    public decimal MontotalMonOste { get; set; }

    public decimal MontosubtotalMonOste { get; set; }

    public decimal MontodescMonOste { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal TipoCambio { get; set; }

    public int? IdXml { get; set; }

    public string Uuid { get; set; } = null!;

    public bool GeneraAnticipo { get; set; }

    public int IdCausa { get; set; }

    public int? IdBasectrocosto { get; set; }

    public string? IdComponente { get; set; }

    public int? MontoRetencionMo { get; set; }

    public string? CondPago { get; set; }

    public string? Localidad { get; set; }

    public bool Facturable { get; set; }

    public decimal? MontoTotalTm { get; set; }

    public decimal? MontoSubtotalTm { get; set; }

    public decimal? MontotalMonOsteTm { get; set; }

    public bool? AplicaResico { get; set; }

    public decimal? FactorRetencionResico { get; set; }

    public decimal? MontoRetencionResico { get; set; }

    public bool? AplicaCedular { get; set; }

    public decimal? FactorImpuestoCedular { get; set; }

    public decimal? MontoImpuestoCedular { get; set; }

    public virtual MttoOstesCausaLib IdCausaNavigation { get; set; } = null!;

    public virtual MttoComponente? IdComponenteNavigation { get; set; }

    public virtual ICollection<InventarioBienesSerD> InventarioBienesSerDs { get; set; } = new List<InventarioBienesSerD>();
}
