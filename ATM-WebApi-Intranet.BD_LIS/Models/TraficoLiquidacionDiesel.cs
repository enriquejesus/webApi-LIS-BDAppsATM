using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionDiesel
{
    public int IdLiqDiesel { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? IdArea { get; set; }

    public decimal? LtsInvIniTan { get; set; }

    public decimal? LtsSumistrado { get; set; }

    public decimal? LtsSubtotal { get; set; }

    public decimal? LtsConsumido { get; set; }

    public decimal? LtsInvFinTanTeo { get; set; }

    public decimal? LtsMedicionTan { get; set; }

    public decimal? LtsFaltanteCom { get; set; }

    public decimal? MontoInvIniTan { get; set; }

    public decimal? MontoSumistrado { get; set; }

    public decimal? MontoSubtotal { get; set; }

    public decimal? MontoConsumido { get; set; }

    public decimal? MontoInvFinTanTeo { get; set; }

    public decimal? MontoMedicionTan { get; set; }

    public decimal? MontoFaltanteCom { get; set; }

    public int? IdAreaPreliq { get; set; }

    public int? NoPreliq { get; set; }

    public int? IdUnidad { get; set; }

    public string? IdModifico { get; set; }

    public string? IdAcepto { get; set; }
}
