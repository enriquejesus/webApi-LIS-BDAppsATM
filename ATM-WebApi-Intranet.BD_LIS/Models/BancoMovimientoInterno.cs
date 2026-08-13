using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoMovimientoInterno
{
    public int IdMovimientoInterno { get; set; }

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

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? DescCuenta { get; set; }

    public string? DescSubcuenta { get; set; }

    public string? DescAux1 { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }
}
