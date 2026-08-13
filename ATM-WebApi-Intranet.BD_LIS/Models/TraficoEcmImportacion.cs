using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoEcmImportacion
{
    public int IdReseteo { get; set; }

    public DateTime FechaExtraccion { get; set; }

    public decimal CombUsado { get; set; }

    public int KmsRecorrido { get; set; }

    public decimal VelMaxUnid { get; set; }

    public decimal DecBloqUnid { get; set; }

    public decimal MaxEnergastada { get; set; }

    public decimal ParadasXcalentamiento { get; set; }

    public decimal? IdCombUsado { get; set; }

    public decimal CombMaxutilizado { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string SistOrigen { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int IdAreaLiq { get; set; }

    public int NoLiquidacion { get; set; }

    public decimal? CostoDiesel { get; set; }

    public decimal? FactTolxliq { get; set; }

    public int Procesadopto { get; set; }
}
