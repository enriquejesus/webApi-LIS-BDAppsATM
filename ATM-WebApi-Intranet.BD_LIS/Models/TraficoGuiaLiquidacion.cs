using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaLiquidacion
{
    public int IdAreaLiq { get; set; }

    public int NoLiquidacion { get; set; }

    public int IdAreaGuia { get; set; }

    public int NoGuia { get; set; }

    public int NoViaje { get; set; }

    public decimal? Flete { get; set; }

    public decimal? FleteLiq { get; set; }

    public decimal? SueldoOperador { get; set; }

    public int IdAreaViaje { get; set; }

    public int? IdAreaPreliq { get; set; }

    public int? NoPreliq { get; set; }
}
