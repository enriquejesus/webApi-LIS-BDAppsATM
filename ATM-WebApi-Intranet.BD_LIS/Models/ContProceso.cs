using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContProceso
{
    public int IdProceso { get; set; }

    public string Nombre { get; set; } = null!;

    public string Comentarios { get; set; } = null!;

    public int IdTipocont { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<ContProcesoAsiento> ContProcesoAsientos { get; set; } = new List<ContProcesoAsiento>();

    public virtual ContTipoContabilidad IdTipocontNavigation { get; set; } = null!;
}
