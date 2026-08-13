using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoGpo
{
    public int IdGpoCuenta { get; set; }

    public int TipoReporte { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Descripcion2 { get; set; } = null!;

    public string DescripcionTotal { get; set; } = null!;

    public string Status { get; set; } = null!;
}
