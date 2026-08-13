using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigSegmentosFinanciero
{
    public int IdRenglon { get; set; }

    public string DescripcionCatalogo { get; set; } = null!;

    public string? Estatus { get; set; }
}
