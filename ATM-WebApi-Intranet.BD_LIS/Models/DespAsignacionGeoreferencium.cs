using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAsignacionGeoreferencium
{
    public int IdAsignacion { get; set; }

    public int Consecutivo { get; set; }

    public string Etiqueta { get; set; } = null!;

    public int Orden { get; set; }

    public int? TipoPunto { get; set; }

    public decimal? Lonpos { get; set; }

    public decimal? Latpos { get; set; }

    public virtual DespAsignacion IdAsignacionNavigation { get; set; } = null!;
}
