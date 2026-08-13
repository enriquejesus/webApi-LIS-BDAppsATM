using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadPermisosGrupo
{
    public string IdPermiso { get; set; } = null!;

    public string IdMenu { get; set; } = null!;

    public string IdGrupo { get; set; } = null!;

    public string IdModulo { get; set; } = null!;

    public virtual SeguridadGrupo IdGrupoNavigation { get; set; } = null!;

    public virtual SeguridadPermiso IdPermisoNavigation { get; set; } = null!;

    public virtual SeguridadMenu SeguridadMenu { get; set; } = null!;
}
