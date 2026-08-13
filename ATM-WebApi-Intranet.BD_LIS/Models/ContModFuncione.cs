using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContModFuncione
{
    public int IdFuncion { get; set; }

    public int IdModulo { get; set; }

    public string? Descripcion { get; set; }

    public int IdTipoPoliza { get; set; }

    public int? Tipogrupo { get; set; }

    public string Essaldoinicial { get; set; } = null!;

    public int IdTipoPolizaSat { get; set; }

    public virtual ICollection<ContPolizaSeries> ContPolizaSeries { get; set; } = new List<ContPolizaSeries>();
}
