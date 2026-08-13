using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespLocalizador
{
    public int IdLocalizador { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<DespMacrosClave> DespMacrosClaves { get; set; } = new List<DespMacrosClave>();
}
