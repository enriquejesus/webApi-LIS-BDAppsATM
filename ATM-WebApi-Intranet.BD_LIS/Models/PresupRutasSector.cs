using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupRutasSector
{
    public int IdSubsector { get; set; }

    public int IdRuta { get; set; }

    public string? Descripcion { get; set; }

    public string? Cargado { get; set; }

    public virtual TraficoSubsector IdSubsectorNavigation { get; set; } = null!;
}
