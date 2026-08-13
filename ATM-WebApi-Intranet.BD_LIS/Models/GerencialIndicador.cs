using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GerencialIndicador
{
    public int IdGerencialIndicador { get; set; }

    public int Tipo { get; set; }

    public string DescIndicador { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int TipoDistribucion { get; set; }
}
