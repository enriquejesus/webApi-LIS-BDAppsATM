using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralReporteIso
{
    public int IdReporte { get; set; }

    public string Modulo { get; set; } = null!;

    public string NombreReporte { get; set; } = null!;

    public string CodigoIso { get; set; } = null!;

    public int Alineacion { get; set; }

    public int Imprime { get; set; }
}
