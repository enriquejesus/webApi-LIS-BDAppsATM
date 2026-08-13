using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasTipoSolicitud
{
    public int IdTipoSolicitud { get; set; }

    public string Descripcion { get; set; } = null!;
}
