using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisAgrupadorOpcionMenu
{
    public int IdSubtipoPoliza { get; set; }

    public int Orden { get; set; }

    public string? OpcionMenu { get; set; }

    public string Tabla { get; set; } = null!;

    public string CamposAfectar { get; set; } = null!;

    public virtual LisAgrupadorTipoPoliza IdSubtipoPolizaNavigation { get; set; } = null!;
}
