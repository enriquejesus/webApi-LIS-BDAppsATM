using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadPerfilEvaluacionop
{
    public int IdPerfil { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual ICollection<SeguridadCriteriosEvaluacionop> SeguridadCriteriosEvaluacionops { get; set; } = new List<SeguridadCriteriosEvaluacionop>();

    public virtual ICollection<SeguridadEvaluacionop> SeguridadEvaluacionops { get; set; } = new List<SeguridadEvaluacionop>();

    public virtual ICollection<SeguridadGrupo> IdGrupos { get; set; } = new List<SeguridadGrupo>();
}
