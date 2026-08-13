using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasEstadosSolicitud
{
    public int IdEstadoSolicitud { get; set; }

    public string NombreInternoEstado { get; set; } = null!;

    public string NombreEstado { get; set; } = null!;
}
