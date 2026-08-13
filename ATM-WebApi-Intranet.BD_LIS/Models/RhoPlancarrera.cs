using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPlancarrera
{
    public int IdPlan { get; set; }

    public string? Nombre { get; set; }

    public int IdEstatus { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<RhoPlancarreraCategoria> RhoPlancarreraCategoria { get; set; } = new List<RhoPlancarreraCategoria>();

    public virtual ICollection<RhoPlancarreraDetalle> RhoPlancarreraDetalles { get; set; } = new List<RhoPlancarreraDetalle>();

    public virtual ICollection<RhoPlancarreraPersonal> RhoPlancarreraPersonals { get; set; } = new List<RhoPlancarreraPersonal>();
}
