using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContAsigModulo
{
    public int IdAsignacionModulo { get; set; }

    public int IdRenglon { get; set; }

    public string Area { get; set; } = null!;

    public string? Depto { get; set; }

    public int IdModulo { get; set; }

    public virtual ContModulo IdModuloNavigation { get; set; } = null!;
}
