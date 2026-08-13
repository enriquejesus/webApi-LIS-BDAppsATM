using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContBasesCentrosCosto
{
    public int IdBasectrocosto { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdGroupcto { get; set; }

    public string? SerieLiq { get; set; }

    public int? ConsecLiq { get; set; }

    public virtual ContBasesCentcostoGroup IdGroupctoNavigation { get; set; } = null!;
}
