using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmDespliegue
{
    public int? NoDes { get; set; }

    public string? IdUsuario { get; set; }

    public string? IdGrupo { get; set; }

    public int? NoMeta { get; set; }

    public decimal? Resultado { get; set; }

    public DateOnly? Fecha { get; set; }

    public string CondSat { get; set; } = null!;

    public string ACorrectiva { get; set; } = null!;

    public string Documento { get; set; } = null!;

    public string Status { get; set; } = null!;
}
