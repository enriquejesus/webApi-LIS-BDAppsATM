using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoExamenmedico
{
    public int IdExamen { get; set; }

    public int IdPersonal { get; set; }

    public int IdTipoexamen { get; set; }

    public int IdCatalogoexamen { get; set; }

    public DateTime Fecha { get; set; }

    public byte? Resultado { get; set; }

    public int? Folio { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? Vencimiento { get; set; }

    public int IdEstatus { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public virtual RhoCatalogoexamenmedico IdCatalogoexamenNavigation { get; set; } = null!;

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual RhoTipoexamenmedico IdTipoexamenNavigation { get; set; } = null!;
}
