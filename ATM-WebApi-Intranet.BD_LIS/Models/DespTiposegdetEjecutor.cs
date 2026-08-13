using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTiposegdetEjecutor
{
    public int IdConsecutivo { get; set; }

    public int IdTipoSeg { get; set; }

    public int IdStatusviaje { get; set; }

    public int TipoEjecutor { get; set; }

    public int IdMacro { get; set; }

    public int OpcionPuntointeres { get; set; }

    public int IdPuntointeres { get; set; }

    public int? IdGeocerca { get; set; }

    public virtual DespTiposegdet DespTiposegdet { get; set; } = null!;

    public virtual DespMacro IdMacroNavigation { get; set; } = null!;

    public virtual DespPuntointere IdPuntointeresNavigation { get; set; } = null!;
}
