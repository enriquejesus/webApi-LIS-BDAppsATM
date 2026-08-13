using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralCondicion
{
    public int IdRenglon { get; set; }

    public int IdConsulta { get; set; }

    public int IdTabla { get; set; }

    public int IdCampo { get; set; }

    public string Operador { get; set; } = null!;

    public string Valor { get; set; } = null!;

    public string? OpLogico { get; set; }
}
