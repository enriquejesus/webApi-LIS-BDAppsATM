using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespLinea
{
    public int IdLinea { get; set; }

    public string Nombre { get; set; } = null!;

    public string NombreCorto { get; set; } = null!;

    public string? NombreFianza { get; set; }

    public string? Tipo { get; set; }

    public int? IdTercero { get; set; }

    public string? RfcLinea { get; set; }

    public string? NumregidtribLinea { get; set; }

    public int? IdPaisLinea { get; set; }

    public int? IdEstadoLinea { get; set; }

    public string? MunicipioLinea { get; set; }

    public string? LocalidadLinea { get; set; }

    public string? ReferenciaLinea { get; set; }

    public int? IdColoniaLinea { get; set; }

    public string? NumExteriorLinea { get; set; }

    public string? NumInteriorLinea { get; set; }

    public string? CalleLinea { get; set; }

    public string? NombrePropietario { get; set; }

    public string? ColoniaLinea { get; set; }

    public string? CpLinea { get; set; }

    public int? IdLocalidadLinea { get; set; }

    public int? IdMunicipioLinea { get; set; }

    public string ClasificacionLinea { get; set; } = null!;

    public virtual SatColonia? IdColoniaLineaNavigation { get; set; }

    public virtual GeneralEstado? IdEstadoLineaNavigation { get; set; }

    public virtual SatLocalidad? IdLocalidadLineaNavigation { get; set; }

    public virtual SatMunicipio? IdMunicipioLineaNavigation { get; set; }

    public virtual GeneralPai? IdPaisLineaNavigation { get; set; }

    public virtual ICollection<MttoUnidadesAdicional> MttoUnidadesAdicionals { get; set; } = new List<MttoUnidadesAdicional>();
}
