using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadModulo
{
    public string IdModulo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Clave { get; set; }

    public int NivelPermisos { get; set; }

    public string? Clave2 { get; set; }

    public virtual ICollection<CxpProveedorExpediente> CxpProveedorExpedientes { get; set; } = new List<CxpProveedorExpediente>();

    public virtual ICollection<FormatoImpresion> FormatoImpresions { get; set; } = new List<FormatoImpresion>();

    public virtual ICollection<GeneralHistorychangeprocess> GeneralHistorychangeprocesses { get; set; } = new List<GeneralHistorychangeprocess>();

    public virtual ICollection<GeneralParametro> GeneralParametros { get; set; } = new List<GeneralParametro>();

    public virtual ICollection<GeneralVentana> GeneralVentanas { get; set; } = new List<GeneralVentana>();

    public virtual ICollection<SeguridadMenu> SeguridadMenus { get; set; } = new List<SeguridadMenu>();

    public virtual ICollection<SeguridadMenusPadre> SeguridadMenusPadres { get; set; } = new List<SeguridadMenusPadre>();

    public virtual ICollection<SeguridadPermiso> SeguridadPermisos { get; set; } = new List<SeguridadPermiso>();

    public virtual ICollection<VistaJ> VistaJs { get; set; } = new List<VistaJ>();
}
