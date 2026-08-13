using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DiarioViaje
{
    public int NoViaje { get; set; }

    public int IdRuta { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? IdIngreso { get; set; }

    public string? IdIngresoGuia { get; set; }

    public string? NumGuia { get; set; }

    public string? NumGuiaAsignado { get; set; }

    public string DescRuta { get; set; } = null!;

    public string? Operador { get; set; }

    public DateTime? FProgIniViaje { get; set; }

    public string? Cliente { get; set; }

    public DateTime? FDespachado { get; set; }

    public string? StatusGuia { get; set; }

    public int? IdConfiguracionviaje { get; set; }

    public int? IdSeguimiento { get; set; }
}
