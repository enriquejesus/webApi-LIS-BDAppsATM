using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCartaPago
{
    public int IdPago { get; set; }

    public int? IdTercero { get; set; }

    public string? NumCartapago { get; set; }

    public decimal? MontoAnticipo { get; set; }

    public decimal? MontoOtradeduccion { get; set; }

    public decimal MontoSubtotal { get; set; }

    public decimal MontoIva { get; set; }

    public DateTime? FechaRealizado { get; set; }

    public DateTime? FechaPago { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public string? FacturaTercero { get; set; }

    public decimal? MontoSaldo { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal? MontoOtroingreso { get; set; }

    public decimal? MontoRetencion { get; set; }

    public int? IdRecepfact { get; set; }

    public string? StatusCartapago { get; set; }

    public int? IdArea { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public decimal MontoIvatotal { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public int? Consideraconsulta { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int IdIva { get; set; }

    public decimal? FactorRetencionResico { get; set; }

    public decimal? ImporteRetencionResico { get; set; }

    public virtual TercerosTercero? IdTerceroNavigation { get; set; }

    public virtual ICollection<TercerosCargoCpago> TercerosCargoCpagos { get; set; } = new List<TercerosCargoCpago>();

    public virtual TercerosCartapagoGuium? TercerosCartapagoGuium { get; set; }

    public virtual ICollection<TercerosIngresoCpago> TercerosIngresoCpagos { get; set; } = new List<TercerosIngresoCpago>();

    public virtual ICollection<TercerosRenglonPagoTercero> TercerosRenglonPagoTerceros { get; set; } = new List<TercerosRenglonPagoTercero>();

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();
}
