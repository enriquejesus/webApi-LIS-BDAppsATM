using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAccionesMacro
{
    public int IdAccionMacro { get; set; }

    public int NoAccionMacro { get; set; }

    public int IdMacro { get; set; }

    public string TipoMensaje { get; set; } = null!;

    public virtual DespAccionesCatalogo NoAccionMacroNavigation { get; set; } = null!;
}
