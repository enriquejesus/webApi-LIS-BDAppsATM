using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CostoRequisicione
{
    public int IdVale { get; set; }

    public DateTime Fecha { get; set; }

    public string Nombre { get; set; } = null!;

    public int? IdOrden { get; set; }

    public decimal? CostoRequisiciones { get; set; }

    public string? IdUnidad { get; set; }

    public int IdArea { get; set; }
}
