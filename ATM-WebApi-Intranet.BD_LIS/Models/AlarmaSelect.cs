using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaSelect
{
    public int IdAlarmaSelect { get; set; }

    public string Dselect { get; set; } = null!;

    public string Dwhere { get; set; } = null!;

    public int IdAlarma { get; set; }

    public string? Dorderby { get; set; }

    public virtual Alarma IdAlarmaNavigation { get; set; } = null!;
}
