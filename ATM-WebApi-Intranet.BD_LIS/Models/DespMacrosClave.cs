using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespMacrosClave
{
    public int IdLocalizador { get; set; }

    public int IdMacro { get; set; }

    public string? ClaveMacro { get; set; }

    public virtual DespLocalizador IdLocalizadorNavigation { get; set; } = null!;

    public virtual DespMacro IdMacroNavigation { get; set; } = null!;
}
