using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralCentroCosto
{
    public int IdCentroCosto { get; set; }

    public string? Descripcion { get; set; }

    public int Idcia { get; set; }

    public string Idcr1 { get; set; } = null!;

    public string Idcr2 { get; set; } = null!;

    public string Idcr3 { get; set; } = null!;

    public string Idcr4 { get; set; } = null!;

    public string Idcr5 { get; set; } = null!;

    public string? Idcr6 { get; set; }

    public string? Activa { get; set; }
}
