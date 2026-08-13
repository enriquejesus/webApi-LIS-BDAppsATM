using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VwAtmHechosViaje
{
    public int NoViaje { get; set; }

    public int IdCliente { get; set; }

    public int? IdOperador { get; set; }

    public int IdRuta { get; set; }

    public string? IdUnidad { get; set; }

    public DateOnly? FechaKey { get; set; }

    public int? Anio { get; set; }

    public int? MesNumero { get; set; }

    public string? MesNombre { get; set; }

    public string StatusViaje { get; set; } = null!;

    public string EstatusTexto { get; set; } = null!;

    public double? T1 { get; set; }

    public double? T2 { get; set; }

    public double? T3 { get; set; }

    public double? T4 { get; set; }

    public double? T5 { get; set; }

    public double? T6 { get; set; }

    public double? T7 { get; set; }

    public double? T8 { get; set; }

    public int CalidadT1 { get; set; }

    public int CalidadT2 { get; set; }

    public int CalidadT3 { get; set; }

    public int CalidadT4 { get; set; }

    public int CalidadT5 { get; set; }

    public int CalidadT6 { get; set; }

    public int CalidadT7 { get; set; }

    public int CalidadT8 { get; set; }

    public int CalidadGeneral { get; set; }

    public string RutaAnioMesKey { get; set; } = null!;
}
