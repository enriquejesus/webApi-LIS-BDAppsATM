using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VContacnpoliza
{
    public string NumCheque { get; set; } = null!;

    public decimal? MontoImporte { get; set; }

    public decimal? TipoCambio { get; set; }

    public string? Status { get; set; }

    public string? Concepto { get; set; }

    public string? NoPoliza { get; set; }

    public string? NoPolizaRegimen { get; set; }

    public DateTime? FConciliado { get; set; }

    public int? IdPoliza { get; set; }

    public int? IdPolizaRegimen { get; set; }

    public decimal? Cargoscont { get; set; }

    public decimal? Abonoscont { get; set; }

    public decimal? Cargosfiscal { get; set; }

    public decimal? Abonosfiscal { get; set; }

    public int IdBanco { get; set; }
}
