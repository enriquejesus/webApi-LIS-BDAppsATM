using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class EtiquetaConfigurable
{
    public string IdEtiqueta { get; set; } = null!;

    public string NombreConfigurable { get; set; } = null!;

    public int IdEmpresa { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string IdModifico { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public DateTime FechaModifico { get; set; }

    public virtual Etiquetum IdEtiquetaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;
}
