using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadCriteriosEvaluacionop
{
    public int IdPerfil { get; set; }

    public int Consecutivo { get; set; }

    public int Evaluacion { get; set; }

    public string? Descripcion { get; set; }

    public string Status { get; set; } = null!;

    public virtual SeguridadPerfilEvaluacionop IdPerfilNavigation { get; set; } = null!;
}
