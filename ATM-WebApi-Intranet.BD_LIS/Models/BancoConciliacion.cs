using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoConciliacion
{
    public int IdConciliacion { get; set; }

    public int IdBanco { get; set; }

    public DateTime FechaConciliacion { get; set; }

    public string NumConciliacion { get; set; } = null!;

    public decimal? SaldoBanco { get; set; }

    public decimal? SaldoConciliadoI { get; set; }

    public decimal? SaldoConciliadoF { get; set; }

    public decimal? SaldoContabilidad { get; set; }

    public decimal? SaldoChktransito { get; set; }

    public decimal? SaldoMovtransito { get; set; }

    public decimal? SaldoDiferencia { get; set; }

    public int? IdPeriodo { get; set; }

    public decimal? SaldoDepositosnoident { get; set; }

    public string? IdIngreso { get; set; }

    public int? Status { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public decimal? TipoCambioFechaconc { get; set; }

    public virtual ICollection<BancoConciliacionDet> BancoConciliacionDets { get; set; } = new List<BancoConciliacionDet>();
}
