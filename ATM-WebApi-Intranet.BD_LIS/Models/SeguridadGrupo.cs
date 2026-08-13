using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadGrupo
{
    public string IdGrupo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<SeguridadMenuGrupo> SeguridadMenuGrupos { get; set; } = new List<SeguridadMenuGrupo>();

    public virtual ICollection<SeguridadPermisosGrupo> SeguridadPermisosGrupos { get; set; } = new List<SeguridadPermisosGrupo>();

    public virtual ICollection<SeguridadUsuario> SeguridadUsuarios { get; set; } = new List<SeguridadUsuario>();

    public virtual ICollection<SeguridadPerfilEvaluacionop> IdPerfils { get; set; } = new List<SeguridadPerfilEvaluacionop>();
}
