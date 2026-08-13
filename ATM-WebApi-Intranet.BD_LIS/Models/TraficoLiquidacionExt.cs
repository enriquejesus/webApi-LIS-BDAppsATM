using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionExt
{
    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public bool IndLiquidacionCanacar { get; set; }

    public int? IdAreaAnt { get; set; }

    public int? NoLiquidacionAnt { get; set; }

    public DateTime? FechaAnt { get; set; }

    public decimal? SalarioDiario { get; set; }

    public int? IdAreaSaldoant { get; set; }

    public int? NoLiquidacionSaldoant { get; set; }

    public decimal? MontoLiqBanamex { get; set; }

    public decimal? MontoLiqEndred { get; set; }

    public int? IdChequeBanamex { get; set; }

    public int? IdChequeEndred { get; set; }

    public decimal? MontoAntSincom { get; set; }

    public decimal? MontoGastosSinad { get; set; }

    public virtual TraficoLiquidacion TraficoLiquidacion { get; set; } = null!;

    public virtual TraficoLiquidacion? TraficoLiquidacionNavigation { get; set; }
}
