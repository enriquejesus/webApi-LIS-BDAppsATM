using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvliq
{
    public int? IdTipoMotor { get; set; }

    public int IdConvliq { get; set; }

    public string? Todo { get; set; }

    public int? IdArea { get; set; }

    public int? TipoLiquidacion { get; set; }

    public int? NoEjes { get; set; }

    public string? TipoRem1 { get; set; }

    public int? IdRuta { get; set; }

    public virtual ICollection<TraficoConvliqren> TraficoConvliqrens { get; set; } = new List<TraficoConvliqren>();
}
