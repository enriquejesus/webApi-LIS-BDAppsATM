using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoOcultaSueldo
{
    public int IdOcultaSueldo { get; set; }

    public int? IdConcepto { get; set; }

    public decimal? MontoDiario { get; set; }

    public decimal? Tope { get; set; }

    public int? Orden { get; set; }

    public string DescConcepto { get; set; } = null!;

    public string DescFacilidad { get; set; } = null!;

    public int? TipoFacilidad { get; set; }

    public int IdFacilidad { get; set; }

    public int? FacilidadContra { get; set; }

    public int? PorcAleatorio { get; set; }

    public int? PorcUtilizacionMax { get; set; }

    public int? PorcUtilizacion { get; set; }

    public int? Automatico { get; set; }

    public int? IdConceptoAutomatico { get; set; }

    public decimal MontoKms { get; set; }

    public decimal MontoTons { get; set; }
}
