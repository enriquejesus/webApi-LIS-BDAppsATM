using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralConsultum
{
    public int IdConsulta { get; set; }

    public int IdModulo { get; set; }

    public int IdTabla { get; set; }

    public string Sintaxis { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime Fecha { get; set; }

    public string? Titulo { get; set; }

    public string Sintaxis2 { get; set; } = null!;

    public virtual ICollection<GeneralConsultad> GeneralConsultads { get; set; } = new List<GeneralConsultad>();
}
