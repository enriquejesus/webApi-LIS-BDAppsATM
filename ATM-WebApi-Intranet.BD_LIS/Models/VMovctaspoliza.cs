using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VMovctaspoliza
{
    public int TipoDoc { get; set; }

    public int IdCheque { get; set; }

    public string? NumCheque { get; set; }

    public int IdBanco { get; set; }

    public int? IdArea { get; set; }

    public DateTime? FElaboracion { get; set; }

    public DateTime? FCobro { get; set; }

    public decimal? MontoImporte { get; set; }

    public string? Status { get; set; }

    public string? Conciliado { get; set; }

    public int? IdConcepto { get; set; }

    public string? DescConcepto { get; set; }

    public string Referencia { get; set; } = null!;

    public decimal? TipoCambio { get; set; }

    public string? Beneficiario { get; set; }

    public int IdTipoDoc { get; set; }

    public int? IdPoliza { get; set; }

    public int? IdPolizaregimen { get; set; }

    public string? NoPoliza { get; set; }

    public string? NoPolizaregimen { get; set; }

    public string? NoPolMov { get; set; }

    public DateTime? FConciliado { get; set; }

    public int Cargoscont { get; set; }

    public int Abonoscont { get; set; }

    public int Cargosreg { get; set; }

    public int Abonosreg { get; set; }
}
