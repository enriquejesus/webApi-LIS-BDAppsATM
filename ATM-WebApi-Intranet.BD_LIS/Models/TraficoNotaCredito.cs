using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoNotaCredito
{
    public int IdNcredito { get; set; }

    public int IdArea { get; set; }

    public string NumNcredito { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int IdCliente { get; set; }

    public string StatusNcred { get; set; } = null!;

    public string? ObservacionesCredito { get; set; }

    public int IdAreaguia { get; set; }

    public int NoGuia { get; set; }

    public string NumGuia { get; set; } = null!;

    public int? IdAreaoc { get; set; }

    public decimal MontoCredito { get; set; }

    public int? NoOc { get; set; }

    public decimal IvaCredito { get; set; }

    public string? NumOc { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? TipoNcredito { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public decimal MontoRetencion { get; set; }

    public int StatusFiscal { get; set; }

    public DateTime? FechaCancel { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public int? IdSerie { get; set; }

    public int? Fiscal { get; set; }

    public string? NoPolizaFiscal { get; set; }

    public int? IdPolizaFiscal { get; set; }

    public DateTime? FechaPolizaFiscal { get; set; }

    public int? Pemex { get; set; }

    public string? Autorizo { get; set; }

    public int IdCompania { get; set; }

    public int IdTipoOperacion { get; set; }

    public int? IdUsoCfdi { get; set; }

    public int? FormaPago { get; set; }

    public int? MetodoPago { get; set; }

    public int IdNotacreditog { get; set; }

    public int? Consecutivo { get; set; }

    public virtual ICollection<GeneralCfdiRelacionado> GeneralCfdiRelacionados { get; set; } = new List<GeneralCfdiRelacionado>();

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;

    public virtual ICollection<TraficoNotaCreditoObservacione> TraficoNotaCreditoObservaciones { get; set; } = new List<TraficoNotaCreditoObservacione>();

    public virtual ICollection<TraficoRenglonNcredito> TraficoRenglonNcreditos { get; set; } = new List<TraficoRenglonNcredito>();
}
