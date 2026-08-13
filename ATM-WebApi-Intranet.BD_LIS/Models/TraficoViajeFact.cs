using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoViajeFact
{
    public int IdViajeFact { get; set; }

    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int IdMultiEmpresaReceptor { get; set; }

    public int IdMultiEmpresaEmisor { get; set; }

    public int? IdAreaFactura { get; set; }

    public int? IdFactura { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal? Monto { get; set; }

    public bool Tercero { get; set; }

    public string? StatusFact { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public bool Excluir { get; set; }
}
