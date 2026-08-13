using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTipoEvento
{
    public int IdTipoEvento { get; set; }

    public int IdClasificacionEvento { get; set; }

    public string Descripcion { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual RhoTiposEventoClasificacion IdClasificacionEventoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<RhoEvento> RhoEventos { get; set; } = new List<RhoEvento>();
}
