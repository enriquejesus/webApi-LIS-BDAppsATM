using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespFianza
{
    public int IdFianza { get; set; }

    public string NumFianza { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? FVencimiento { get; set; }

    public DateTime? FEmision { get; set; }

    public virtual ICollection<DespRemolquecontrol> DespRemolquecontrols { get; set; } = new List<DespRemolquecontrol>();
}
