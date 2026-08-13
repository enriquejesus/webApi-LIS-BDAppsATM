using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalarioComisionDet
{
    public int IdSalario { get; set; }

    public int Renglon { get; set; }

    public int IdArea { get; set; }

    public int IdTipoRuta { get; set; }

    public int IdTipoOperacion { get; set; }

    public string Combina { get; set; } = null!;

    public int IdTipoUnidad { get; set; }

    public decimal? Comision { get; set; }
}
