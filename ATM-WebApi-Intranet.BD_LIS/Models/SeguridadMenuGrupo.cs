using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadMenuGrupo
{
    public string IdMenu { get; set; } = null!;

    public string IdGrupo { get; set; } = null!;

    public string IdModulo { get; set; } = null!;

    public int? TipoPermiso { get; set; }

    public virtual SeguridadGrupo IdGrupoNavigation { get; set; } = null!;

    public virtual SeguridadMenu SeguridadMenu { get; set; } = null!;
}
