using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadPermiso
{
    public string IdPermiso { get; set; } = null!;

    public string IdModulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual SeguridadModulo IdModuloNavigation { get; set; } = null!;

    public virtual ICollection<SeguridadPermisosGrupo> SeguridadPermisosGrupos { get; set; } = new List<SeguridadPermisosGrupo>();
}
