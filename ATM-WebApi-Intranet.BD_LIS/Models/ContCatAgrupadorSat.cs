using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatAgrupadorSat
{
    public int IdCatAgrupa { get; set; }

    public string Categoria { get; set; } = null!;

    public string? IdCodigo { get; set; }

    public string? RangoIni { get; set; }
}
