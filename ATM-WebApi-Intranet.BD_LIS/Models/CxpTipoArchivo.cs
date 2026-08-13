using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpTipoArchivo
{
    public int IdTipo { get; set; }

    public string? Descripcion { get; set; }

    public string? Extenciones { get; set; }

    public virtual ICollection<CxpProveedorExpediente> CxpProveedorExpedientes { get; set; } = new List<CxpProveedorExpediente>();
}
