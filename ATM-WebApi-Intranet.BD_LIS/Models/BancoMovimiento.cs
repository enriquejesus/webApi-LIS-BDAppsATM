using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoMovimiento
{
    public int IdMovimiento { get; set; }

    public int IdBanco { get; set; }

    public int? IdConcepto { get; set; }

    public string? NumMovimiento { get; set; }

    public string? Referencia { get; set; }

    public DateTime? FElaboracion { get; set; }

    public DateTime? FCargo { get; set; }

    public decimal? MontoImporte { get; set; }

    public string? Conciliado { get; set; }

    public string? Concepto { get; set; }

    public int? PeriodoCorte { get; set; }

    public int? IdArea { get; set; }

    public string? Status { get; set; }

    public string? DescConcepto { get; set; }

    public decimal? TipoCambio { get; set; }

    public string? TipoMovto { get; set; }

    public string? ConciliadoDes { get; set; }

    public int? IdCliente { get; set; }

    public DateTime? FConciliado { get; set; }

    public string? NumConciliacion { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? TipoOrigen { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdMonedaBase { get; set; }

    public int? IdMovimientoInterno { get; set; }

    public int? IdPolizaRegimen { get; set; }

    public int? Segmentado { get; set; }

    public decimal MontoTransferido { get; set; }

    public int Estatussegmentado { get; set; }

    public int? IdDepositosegmentado { get; set; }

    public int NaturalezaConcepto { get; set; }

    public DateTime? FDepositonoident { get; set; }

    public DateTime? FDepositoident { get; set; }

    public string? Observaciones { get; set; }

    public bool? DepositoMulticliente { get; set; }

    public int? StatusAfectaEfectivo { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public string? NoPolizaDepmulti { get; set; }

    public DateTime? FechaContabilizadoDepmulti { get; set; }

    public int IdMetodoPago { get; set; }

    public string? CuentaOrigenSat { get; set; }

    public string? RfcClienteSat { get; set; }

    public string? NumChequeSat { get; set; }

    public byte? IndTipoBancoSat { get; set; }

    public int? IdBancosat { get; set; }

    public string? BancoExtranjeroSat { get; set; }

    public bool? Factoraje { get; set; }

    public int IdMetPagoFactoraje { get; set; }

    public decimal MontoComision { get; set; }

    public int IdTipoSegmentacion { get; set; }

    public bool EsFactoraje { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public bool? DepositoMulticlienteCons { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public virtual ICollection<BancoInterfase> BancoInterfases { get; set; } = new List<BancoInterfase>();

    public virtual ICollection<BancoTransferencium> BancoTransferencia { get; set; } = new List<BancoTransferencium>();

    public virtual TraficoCliente? IdClienteNavigation { get; set; }

    public virtual BancoConcepto? IdConceptoNavigation { get; set; }

    public virtual FiscalClienteMetodoPago IdMetodoPagoNavigation { get; set; } = null!;

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();
}
