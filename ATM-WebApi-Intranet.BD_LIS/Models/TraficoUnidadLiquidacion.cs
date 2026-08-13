using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoUnidadLiquidacion
{
    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int Consecutivo { get; set; }

    public int KmsUnidad { get; set; }

    public int KmsReal { get; set; }

    public int KmsFinales { get; set; }

    public decimal RendReseteo { get; set; }

    public int IdAreaViaje { get; set; }

    public int NoViaje { get; set; }
}
