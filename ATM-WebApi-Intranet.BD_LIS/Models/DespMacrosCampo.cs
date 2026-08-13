using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespMacrosCampo
{
    public int IdMacro { get; set; }

    public int IdCampo { get; set; }

    public string? Nombre { get; set; }

    public int? TipoCampo { get; set; }

    public string? Requerido { get; set; }

    public int Tamano { get; set; }

    public int ValorCampo { get; set; }

    public virtual DespMacro IdMacroNavigation { get; set; } = null!;
}
