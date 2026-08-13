using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTiposegdetEjecutor
{
    public int IdConsecutivo { get; set; }

    public int IdTipoSeg { get; set; }

    public int IdStatus { get; set; }

    public string TipoAccion { get; set; } = null!;

    public int IdMacro { get; set; }

    public int IdClasificacionpunto { get; set; }

    public virtual TlocalClasificacionpunto IdClasificacionpuntoNavigation { get; set; } = null!;

    public virtual DespMacro IdMacroNavigation { get; set; } = null!;

    public virtual TlocalTiposegdet TlocalTiposegdet { get; set; } = null!;
}
