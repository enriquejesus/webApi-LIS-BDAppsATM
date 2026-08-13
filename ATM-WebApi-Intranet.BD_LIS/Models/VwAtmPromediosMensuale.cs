using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VwAtmPromediosMensuale
{
    public int IdRuta { get; set; }

    public int? Anio { get; set; }

    public int? MesNumero { get; set; }

    public string? MesNombre { get; set; }

    public double? AvgT1 { get; set; }

    public double? AvgT2 { get; set; }

    public double? AvgT5 { get; set; }

    public double? AvgT8 { get; set; }

    public double? AvgT3 { get; set; }

    public double? AvgT4 { get; set; }

    public double? AvgT6 { get; set; }

    public double? AvgT7 { get; set; }

    public int? TotalViajesValidos { get; set; }

    public string RutaAnioMesKey { get; set; } = null!;
}
