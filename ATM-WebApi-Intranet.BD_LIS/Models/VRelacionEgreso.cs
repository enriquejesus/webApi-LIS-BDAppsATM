using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VRelacionEgreso
{
    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int IdPersonal { get; set; }

    public string Nombre { get; set; } = null!;

    public string DescConcepto { get; set; } = null!;

    public decimal? MontoAntcantv { get; set; }

    public decimal? MontoConcepto { get; set; }

    public decimal? IvaConcepto { get; set; }

    public DateTime FechaLiquidacion { get; set; }

    public int Valor { get; set; }

    public int NoLiquidacion { get; set; }
}
