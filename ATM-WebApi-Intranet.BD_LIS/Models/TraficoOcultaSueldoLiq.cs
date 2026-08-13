using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoOcultaSueldoLiq
{
    public int IdOcultaSueldo { get; set; }

    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public int? TipoFacilidad { get; set; }

    public int? IdConcepto { get; set; }

    public string DescConcepto { get; set; } = null!;

    public decimal? Tope { get; set; }

    public decimal? PorcUtilizacion { get; set; }

    public int? Automatico { get; set; }

    public decimal MontoDiario { get; set; }

    public decimal MontoKms { get; set; }

    public decimal MontoTons { get; set; }

    public DateTime FechaLiq { get; set; }

    public decimal? MontoMaximo { get; set; }

    public decimal MontoContrapartida { get; set; }

    public virtual TraficoLiquidacion TraficoLiquidacion { get; set; } = null!;
}
