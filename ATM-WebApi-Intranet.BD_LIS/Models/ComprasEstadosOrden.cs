using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasEstadosOrden
{
    public int IdEstadoOrden { get; set; }

    public string NombreInternoEstado { get; set; } = null!;

    public string NombreEstado { get; set; } = null!;
}
