using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsSeguimientosolicitud
{
    public int IdSegsolicitud { get; set; }

    public int IdStatusSeg { get; set; }

    public int IdSolicitud { get; set; }

    public DateTime FechaStatusSeg { get; set; }

    public string Posicion { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdRemolque { get; set; } = null!;

    public string IdUnidad { get; set; } = null!;

    public string NotaSeguimiento { get; set; } = null!;

    public int? IdArea { get; set; }

    public virtual MttoUnidade IdRemolqueNavigation { get; set; } = null!;

    public virtual ConsSolicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual ConsStatusseguimiento IdStatusSegNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
