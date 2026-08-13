using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VistaJ
{
    public string IdVista { get; set; } = null!;

    public string? IdModulo { get; set; }

    public string? Descripcion { get; set; }

    public bool? Configurable { get; set; }

    public virtual SeguridadModulo? IdModuloNavigation { get; set; }

    public virtual ICollection<VistaDet> VistaDets { get; set; } = new List<VistaDet>();

    public virtual ICollection<VistaUsuario1> VistaUsuario1s { get; set; } = new List<VistaUsuario1>();
}
