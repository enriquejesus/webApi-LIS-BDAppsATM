using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalTipoTercero
{
    public int IdTipotercero { get; set; }

    public string? Descripcion { get; set; }

    public string? Clave { get; set; }

    public string? Status { get; set; }
}
