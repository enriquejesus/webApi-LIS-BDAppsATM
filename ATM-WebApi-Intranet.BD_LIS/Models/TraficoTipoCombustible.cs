using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTipoCombustible
{
    public int IdTipoCombustible { get; set; }

    public string TipoCombustible { get; set; } = null!;

    public string NombreComb { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public bool? AplicaIeps { get; set; }
}
