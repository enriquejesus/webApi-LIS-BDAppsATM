using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoEvento
{
    public int IdEvento { get; set; }

    public int IdArea { get; set; }

    public int? IdTipoEvento { get; set; }

    public int IdPersonal { get; set; }

    public int IdEstatus { get; set; }

    public string NumEvento { get; set; } = null!;

    public DateTime FechaInicial { get; set; }

    public DateTime FechaFinal { get; set; }

    public string Observaciones { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual RhoTipoEvento? IdTipoEventoNavigation { get; set; }
}
