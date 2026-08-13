using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Accidente
{
    public int IdArea { get; set; }

    public int IdAccidente { get; set; }

    public DateTime Fecha { get; set; }

    public string NumAccidente { get; set; } = null!;

    public DateTime Hora { get; set; }

    public string? SiniestroNo { get; set; }

    public string? Lugar { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int IdOperador { get; set; }

    public int? VelAprox { get; set; }

    public string? Calle { get; set; }

    public string? SenialTraficoSem { get; set; }

    public string? NoLicencia { get; set; }

    public string? Otro1TipoVehiculo { get; set; }

    public int? Otro1VelAprox { get; set; }

    public string? Otro1Calle { get; set; }

    public string? Otro1SenialSem { get; set; }

    public string? Otro1NoPlacas { get; set; }

    public string? Otro1NoLicencia { get; set; }

    public string? Otro2TipoVehiculo { get; set; }

    public int? Otro2VelAprox { get; set; }

    public string? Otro2Calle { get; set; }

    public string? Otro2SenialSem { get; set; }

    public string? Otro2NoLicencia { get; set; }

    public string? Otro2NoPlacas { get; set; }

    public string? ObjectoProvoco { get; set; }

    public string? CalleAccidente { get; set; }

    public string? EntreCalle { get; set; }

    public string? YCalle { get; set; }

    public string? Poblado { get; set; }

    public string? Carretera { get; set; }

    public int? Km { get; set; }

    public string? Ciudad { get; set; }

    public string? NombreAutoridad { get; set; }

    public string? PlacaAutoridad { get; set; }

    public string? NombreDelegacion { get; set; }

    public string? NoActaDelegacion { get; set; }

    public string? VersionNuesCond { get; set; }

    public string? VersionOtroCond { get; set; }

    public string? Observarciones { get; set; }

    public string? IdRemolque { get; set; }

    public int? IdAreaunidad { get; set; }

    public int? IdDeptounidad { get; set; }

    public int? ProcedeSino { get; set; }

    public virtual AccidentesEvaluacion? AccidentesEvaluacion { get; set; }
}
