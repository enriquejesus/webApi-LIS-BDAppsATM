using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTipoexamenmedico
{
    public int IdTipoexamen { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int IdEstatus { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<RhoCatalogoexamenmedico> RhoCatalogoexamenmedicos { get; set; } = new List<RhoCatalogoexamenmedico>();

    public virtual ICollection<RhoExamenmedico> RhoExamenmedicos { get; set; } = new List<RhoExamenmedico>();
}
