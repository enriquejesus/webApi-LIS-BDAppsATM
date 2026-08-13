using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasTiposPiso
{
    public string IdMarca { get; set; } = null!;

    public int IdTipoPiso { get; set; }

    public string? Nombre { get; set; }
}
