using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsumoInmediato
{
    public int IdVale { get; set; }

    public DateTime? Fecha { get; set; }

    public string Nombre { get; set; } = null!;

    public int? IdOrdenmtto { get; set; }

    public decimal? ConsumoInmediato1 { get; set; }

    public string? IdUnidad { get; set; }

    public int IdArea { get; set; }
}
