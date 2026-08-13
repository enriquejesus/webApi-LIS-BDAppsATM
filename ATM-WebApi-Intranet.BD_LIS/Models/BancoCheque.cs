using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoCheque
{
    public int IdCheque { get; set; }

    public int IdBanco { get; set; }

    public int? IdArea { get; set; }

    public DateTime? FElaboracion { get; set; }

    public DateTime? FCobro { get; set; }

    public string? Beneficiario { get; set; }

    public decimal? MontoImporte { get; set; }

    public string? NumCheque { get; set; }

    public string? Observaciones { get; set; }

    public string? Status { get; set; }

    public string? Conciliado { get; set; }

    public string? Impreso { get; set; }

    public int? IdPeriodo { get; set; }

    public string? Concepto { get; set; }

    public int? IdConcepto { get; set; }

    public decimal? TipoCambio { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? OrigenCheque { get; set; }

    public int? TipoOrigen { get; set; }

    public DateTime? FCancelacion { get; set; }

    public DateTime? FConciliado { get; set; }

    public string? NumConciliacion { get; set; }

    public decimal? MontoSubtotal { get; set; }

    public decimal? MontoIva { get; set; }

    public decimal? MontoRetencion { get; set; }

    public decimal? MontoReth { get; set; }

    public string? NoPolizaRegimen { get; set; }

    public int? IdPoliza { get; set; }

    public int? IdPolizaRegimen { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdMonedaBase { get; set; }

    public int? IdMonedaPago { get; set; }

    public decimal? TipoCambioPago { get; set; }

    public int? Leyenda { get; set; }

    public int? IdSoldirecta { get; set; }

    public int IdTipoDoc { get; set; }

    public int? TipoTransferencia { get; set; }

    public int Exportado { get; set; }

    public string? IdUsuario { get; set; }

    public int IdConfig { get; set; }

    public int NaturalezaConcepto { get; set; }

    public int? IdPolizareclasificacion { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int Completo { get; set; }

    public int? Nomina { get; set; }

    public DateTime? Fechacanceldifmes { get; set; }

    public int? IdChequecancel { get; set; }

    public string? NoPolizacancel { get; set; }

    public string? NoPolizaFiscal { get; set; }

    public int? IdPolizaFiscal { get; set; }

    public DateTime FechaEntrego { get; set; }

    public int? IdTransferencia { get; set; }

    public string? NumTransferencia { get; set; }

    public int? OrigenTransferencia { get; set; }

    public int? CompFiscal { get; set; }

    public string? ClaveOperacion { get; set; }

    public string? Disponibilidad { get; set; }

    public string? Referencia2 { get; set; }

    public int? ContabilizaIndividual { get; set; }

    public DateTime? FechaContabilizadoIva { get; set; }

    public string? NoPolizaIva { get; set; }

    public int? IdCuentaBeneficiario { get; set; }

    public int? IdMetodoPago { get; set; }

    public string? CuentaOrigenSat { get; set; }

    public string? RfcBeneficiarioSat { get; set; }

    public string? NumChequeSat { get; set; }

    public byte? IndTipoBancoSat { get; set; }

    public int? IdBancosat { get; set; }

    public string? BancoExtranjeroSat { get; set; }

    public string? StatusSap { get; set; }

    public bool Prorrateo { get; set; }

    public int? PeriodoIni { get; set; }

    public int? PeriodoFin { get; set; }

    public int? Periodos { get; set; }

    public int? IdXml { get; set; }

    public string? UuidPagos { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual ICollection<BancoChequeDetalle> BancoChequeDetalles { get; set; } = new List<BancoChequeDetalle>();

    public virtual ICollection<BancoReclasificacionGto> BancoReclasificacionGtos { get; set; } = new List<BancoReclasificacionGto>();

    public virtual TraficoBanco IdBancoNavigation { get; set; } = null!;

    public virtual BancoConcepto? IdConceptoNavigation { get; set; }

    public virtual BancoConfigarchivo IdConfigNavigation { get; set; } = null!;

    public virtual FiscalClienteMetodoPago? IdMetodoPagoNavigation { get; set; }

    public virtual SeguridadUsuario? IdUsuarioNavigation { get; set; }

    public virtual ICollection<TraficoAnticipo> TraficoAnticipos { get; set; } = new List<TraficoAnticipo>();

    public virtual ICollection<TraficoLiquidacion> TraficoLiquidacions { get; set; } = new List<TraficoLiquidacion>();
}
