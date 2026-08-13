using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClienteNotificado
{
    public int IdClienteNotificado { get; set; }

    public int IdCliente { get; set; }

    public string RfcNotificado { get; set; } = null!;

    public string NombreNotificado { get; set; } = null!;

    public string? NumregidtribNotificado { get; set; }

    public int IdPaisNotificado { get; set; }

    public int IdEstadoNotificado { get; set; }

    public string? MunicipioNotificado { get; set; }

    public string? LocalidadNotificado { get; set; }

    public string? ReferenciaNotificado { get; set; }

    public int? IdColoniaNotificado { get; set; }

    public int? IdLocalidadNotificado { get; set; }

    public int? IdMunicipioNotificado { get; set; }

    public string? NumExteriorNotificado { get; set; }

    public string? NumInteriorNotificado { get; set; }

    public string CalleNotificado { get; set; } = null!;

    public string? CpNotificado { get; set; }

    public string? ColoniaNotificado { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual SatColonia? IdColoniaNotificadoNavigation { get; set; }

    public virtual GeneralEstado IdEstadoNotificadoNavigation { get; set; } = null!;

    public virtual SatLocalidad? IdLocalidadNotificadoNavigation { get; set; }

    public virtual SatMunicipio? IdMunicipioNotificadoNavigation { get; set; }

    public virtual GeneralPai IdPaisNotificadoNavigation { get; set; } = null!;
}
