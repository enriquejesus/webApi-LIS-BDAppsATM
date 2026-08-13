using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoTransferencium
{
    public int IdTransferencia { get; set; }

    public DateTime? FElaboracion { get; set; }

    public string NumTransferencia { get; set; } = null!;

    public string? Referencia { get; set; }

    public int IdBancoOri { get; set; }

    public int? IdConceptoOri { get; set; }

    public decimal? TCambioOri { get; set; }

    public string? DescConceptoOri { get; set; }

    public int? IdBancoDes { get; set; }

    public int? IdConceptoDes { get; set; }

    public decimal? TCambioDes { get; set; }

    public decimal? TCambioOrides { get; set; }

    public decimal? MontoOri { get; set; }

    public decimal? MontoDes { get; set; }

    public string? Observaciones { get; set; }

    public string? Conciliado { get; set; }

    public string? Concepto { get; set; }

    public int? PeriodoCorte { get; set; }

    public int? IdArea { get; set; }

    public string? Status { get; set; }

    public string? ConciliadoDes { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdMonedaBase { get; set; }

    public int NaturalezaConceptoO { get; set; }

    public int NaturalezaConceptoD { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public DateTime? FConciliado { get; set; }

    public string? NumConciliacion { get; set; }

    public string? NoPolizaFiscal { get; set; }

    public int? IdPolizaFiscal { get; set; }

    public int? IdMetodoPagoOri { get; set; }

    public int? IdMetodoPagoDes { get; set; }

    public int? IdDeposito { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual BancoConcepto? IdConceptoDesNavigation { get; set; }

    public virtual BancoConcepto? IdConceptoOriNavigation { get; set; }

    public virtual BancoMovimiento? IdDepositoNavigation { get; set; }

    public virtual FiscalClienteMetodoPago? IdMetodoPagoDesNavigation { get; set; }

    public virtual FiscalClienteMetodoPago? IdMetodoPagoOriNavigation { get; set; }
}
