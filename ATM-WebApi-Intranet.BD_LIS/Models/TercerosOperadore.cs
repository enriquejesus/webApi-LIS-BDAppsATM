using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosOperadore
{
    public int IdTerceroOperador { get; set; }

    public int IdTercero { get; set; }

    public int IdPersonal { get; set; }

    public string FolioLicenciaPersonalTercero { get; set; } = null!;

    public string? NumregidtribTerceroOp { get; set; }

    public int IdPaisTerceroOperador { get; set; }

    public int IdEstadoIdTerceroOperador { get; set; }

    public string? MunicipioTerceroOperador { get; set; }

    public string? LocalidadTerceroOperador { get; set; }

    public string? ReferenciaTerceroOperador { get; set; }

    public int? IdColoniaTerceroOperador { get; set; }

    public int? IdLocalidadTerceroOperador { get; set; }

    public int? IdMunicipioTerceroOperador { get; set; }

    public string? NumExteriorTerceroOperador { get; set; }

    public string? NumInteriorTerceroOperador { get; set; }

    public string CalleTerceroOperador { get; set; } = null!;

    public string? CpTerceroOperador { get; set; }

    public string? ColoniaTerceroOperador { get; set; }

    public virtual SatColonia? IdColoniaTerceroOperadorNavigation { get; set; }

    public virtual GeneralEstado IdEstadoIdTerceroOperadorNavigation { get; set; } = null!;

    public virtual SatLocalidad? IdLocalidadTerceroOperadorNavigation { get; set; }

    public virtual SatMunicipio? IdMunicipioTerceroOperadorNavigation { get; set; }

    public virtual GeneralPai IdPaisTerceroOperadorNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual TercerosTercero IdTerceroNavigation { get; set; } = null!;
}
