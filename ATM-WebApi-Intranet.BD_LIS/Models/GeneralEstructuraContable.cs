using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralEstructuraContable
{
    public int IdCuenta { get; set; }

    public string? Descripcion { get; set; }

    public int Idcia { get; set; }

    public string Idcr1 { get; set; } = null!;

    public string Idcr2 { get; set; } = null!;

    public string Idcr3 { get; set; } = null!;

    public string Idcr4 { get; set; } = null!;

    public string Idcr5 { get; set; } = null!;

    public string Idcr6 { get; set; } = null!;

    public string Idcr7 { get; set; } = null!;

    public string Idcr8 { get; set; } = null!;

    public string Activa { get; set; } = null!;

    public string Alias { get; set; } = null!;

    public string? Grupos { get; set; }
}
