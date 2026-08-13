using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTiposegdetAccion
{
    public int IdAccion { get; set; }

    public int IdTipoSeg { get; set; }

    public int IdStatus { get; set; }

    public string? Descripcion { get; set; }

    public string Opcion { get; set; } = null!;

    public virtual TlocalTiposegdet TlocalTiposegdet { get; set; } = null!;
}
