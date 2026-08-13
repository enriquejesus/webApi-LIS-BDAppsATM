using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasTipoorden
{
    public int IdTipoorden { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? DescCorta { get; set; }

    public string Estatus { get; set; } = null!;
}
