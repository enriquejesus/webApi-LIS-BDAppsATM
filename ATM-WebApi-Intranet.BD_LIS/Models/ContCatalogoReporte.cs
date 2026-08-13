using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoReporte
{
    public int IdTipoReporte { get; set; }

    public string TituloReporte { get; set; } = null!;

    public string SubtituloReporte { get; set; } = null!;

    public string? Status { get; set; }
}
