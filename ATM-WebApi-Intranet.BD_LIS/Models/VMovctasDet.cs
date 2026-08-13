using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VMovctasDet
{
    public int TipoDoc { get; set; }

    public int IdCheque { get; set; }

    public string? NumCheque { get; set; }

    public int? IdBanco { get; set; }

    public int? IdArea { get; set; }

    public DateTime? FElaboracion { get; set; }

    public DateTime? FCobro { get; set; }

    public decimal? MontoImporte { get; set; }

    public string? Status { get; set; }

    public string? Conciliado { get; set; }

    public int? IdConcepto { get; set; }

    public string? DescConcepto { get; set; }

    public string? Referencia { get; set; }

    public decimal? TipoCambio { get; set; }

    public string? Beneficiario { get; set; }

    public int IdTipoDoc { get; set; }

    public int NaturalezaConcepto { get; set; }

    public DateTime? FCancelacion { get; set; }

    public int? TipoTransferencia { get; set; }

    public decimal? TipoCambioPago { get; set; }

    public decimal? TipoCambioreal { get; set; }

    public string? Observaciones { get; set; }

    public int Consecutivo { get; set; }
}
