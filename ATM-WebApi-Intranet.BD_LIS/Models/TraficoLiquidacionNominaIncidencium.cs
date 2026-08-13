using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionNominaIncidencium
{
    public int IdIncidencia { get; set; }

    public int IdPersonal { get; set; }

    public DateTime Fecha { get; set; }

    public int Tipo { get; set; }

    public string? Comentarios { get; set; }

    public int IdAreaLiq { get; set; }

    public int NoLiquidacion { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? IdCancelacion { get; set; }

    public DateTime? FechaCancelacion { get; set; }
}
