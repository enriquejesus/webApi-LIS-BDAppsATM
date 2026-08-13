using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionNomina
{
    public int IdNomina { get; set; }

    public int IdArea { get; set; }

    public int NoNomina { get; set; }

    public string Estatus { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public int? Operador { get; set; }

    public string? Observaciones { get; set; }

    public int? DiasNomina { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? IdAcepto { get; set; }

    public DateTime? FechaAcepto { get; set; }

    public string? IdCancelacion { get; set; }

    public DateTime? FechaCancelacion { get; set; }
}
